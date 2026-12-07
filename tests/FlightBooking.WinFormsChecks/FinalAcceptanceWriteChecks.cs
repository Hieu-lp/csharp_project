using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using FlightBooking.BUS;
using FlightBooking.DAO;
using FlightBooking.DTO;
using FlightBooking.WinForms;
using Microsoft.Data.SqlClient;
using NPOI.HSSF.UserModel;

// New, opt-in write mode. Never changes schema or calls the older test runners.
internal static class FinalAcceptanceWriteChecks
{
    const string Target = "FlightBooking_FinalAcceptance_ManagementTests";
    static T F<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o)!;
    static IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in All(x))yield return y;}}
    static void Call(object o,string n,params object[] args)=>o.GetType().GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(o,args);
    static void Click(Form f,string text)=>All(f).OfType<Button>().Single(x=>x.Text==text).PerformClick();
    static void Verify(string cs)
    {
        var cfg=new SqlConnectionStringBuilder(cs);
        string? server=Environment.GetEnvironmentVariable("FLIGHTBOOKING_EXPECTED_TEST_SERVER");
        if(cfg.InitialCatalog!=Target || !cfg.IntegratedSecurity || cfg.AttachDBFilename.Length!=0 || cfg.UserInstance || cfg.FailoverPartner.Length!=0 || cfg.ApplicationIntent!=ApplicationIntent.ReadWrite || string.IsNullOrWhiteSpace(server))
            throw new InvalidOperationException("Wrong dedicated Windows test connection; no writes executed.");
        if(Environment.GetEnvironmentVariable("FLIGHTBOOKING_SQL_WRITE_APPROVAL")!="APPROVE_FINAL_ACCEPTANCE_WRITES")
            throw new InvalidOperationException("Explicit Final acceptance write approval missing.");
        using var c=new MyConnection(cs).Open();
        using var cmd=new SqlCommand(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"FinalAcceptancePreflight.sql")),c);
        cmd.Parameters.AddWithValue("@ExpectedServer",server);
        cmd.Parameters.AddWithValue("@WriteApproval","APPROVE_FINAL_ACCEPTANCE_WRITES");
        using var reader=cmd.ExecuteReader();int n=0;
        while(reader.Read()){if(!reader.GetBoolean(1))throw new InvalidOperationException("Write preflight BLOCKED: "+reader.GetString(0)+": "+reader.GetString(2));n++;}
        if(n!=16)throw new InvalidOperationException("All 16 strict gates are required.");
        Console.WriteLine("PASS: 16 Final-compatible write gates; real Windows writer, no access to Final.");
    }
    public static void Run(Form host,Action<bool,string> check)
    {
        string cs=Environment.GetEnvironmentVariable("FLIGHTBOOKING_FINAL_ACCEPTANCE_CONNECTION")??throw new InvalidOperationException("Set FLIGHTBOOKING_FINAL_ACCEPTANCE_CONNECTION.");
        Verify(cs); // Must precede GUI construction, fixture creation and application configuration.
        Environment.SetEnvironmentVariable("ConnectionStrings__FlightBookingDB",cs);
        using var observer=new MyConnection(cs).Open();
        object Scalar(string q,params (string,object)[] args){using var cmd=new SqlCommand(q,observer);foreach(var (n,v) in args)cmd.Parameters.AddWithValue(n,v);return cmd.ExecuteScalar()!;}
        string tag="ACC-"+Guid.NewGuid().ToString("N")[..12];
        string digits=(DateTime.UtcNow.Ticks%1000000).ToString("D6");
        string Phone(int i)=>"09"+digits+i.ToString("D2");
        var bus=new NhanVienBUS();
        var legacy=new NhanVienDTO{HoTen=tag+" LEGACY NULL",DienThoai=Phone(90),Email=tag+"legacy@example.test",ChucVu="QA",NgayVaoLam=new(2020,1,1),TrangThai="ACTIVE"};
        check(bus.ThemNhanVien(legacy)==null,"create labelled legacy-compatible NULL fixture through BUS/DAO");
        using(var form=new QuanLyNhanVienForm())
        {
            form.Show(host);Application.DoEvents();
            F<TextBox>(form,"oHoTen").Text=tag;F<TextBox>(form,"oDienThoai").Text=Phone(91);F<TextBox>(form,"oEmail").Text=tag+"@example.test";F<TextBox>(form,"oChucVu").Text="QA";
            F<CheckBox>(form,"coLuong").Checked=true;F<NumericUpDown>(form,"oLuong").Value=12345678.90m;
            F<TextBox>(form,"oDiaChi").Text="Địa chỉ kiểm thử Hà Nội";F<ComboBox>(form,"oGioiTinh").Text="Nữ";
            string messages=Dialogs(()=>Click(form,"Thêm"));
            check(messages.Contains("Đã thêm nhân viên"),"actual GUI add event returns success after BUS/DAO SQL save");
            using var cmd=new SqlCommand("SELECT employee_id,salary,address,gender FROM EMPLOYEE WHERE email=@email",observer);cmd.Parameters.AddWithValue("@email",tag+"@example.test");
            using(var rd=cmd.ExecuteReader()){check(rd.Read()&&rd.GetDecimal(1)==12345678.90m&&rd.GetString(2)=="Địa chỉ kiểm thử Hà Nội"&&rd.GetString(3)=="Nu","independent SQL confirms salary cents, Unicode address and normalized gender");Console.WriteLine($"SQL_EVIDENCE employee_id={rd.GetInt32(0)} salary={rd.GetDecimal(1)} address={rd.GetString(2)} gender={rd.GetString(3)}");}
            form.Close();
        }
        using(var form=new QuanLyNhanVienForm())
        {
            form.Show(host);Application.DoEvents();var list=F<ListView>(form,"danhSach");
            list.Items.Cast<ListViewItem>().Single(x=>((NhanVienDTO)x.Tag!).Email==tag+"@example.test").Selected=true;Application.DoEvents();
            check(F<NumericUpDown>(form,"oLuong").Value==12345678.90m&&F<TextBox>(form,"oDiaChi").Text=="Địa chỉ kiểm thử Hà Nội"&&F<ComboBox>(form,"oGioiTinh").Text=="Nữ","reopening GUI reloads persisted employee profile");
            F<NumericUpDown>(form,"oLuong").Value=23456789.12m;F<TextBox>(form,"oDiaChi").Text="Địa chỉ đã sửa Đà Nẵng";F<ComboBox>(form,"oGioiTinh").Text="Nam";
            check(Dialogs(()=>Click(form,"Cập nhật")).Contains("Đã cập nhật"),"actual GUI update event saves profile");
            Click(form,"Tải lại");list.Items.Cast<ListViewItem>().Single(x=>((NhanVienDTO)x.Tag!).Email==tag+"@example.test").Selected=true;Application.DoEvents();
            check(F<NumericUpDown>(form,"oLuong").Value==23456789.12m&&F<TextBox>(form,"oDiaChi").Text=="Địa chỉ đã sửa Đà Nẵng"&&F<ComboBox>(form,"oGioiTinh").Text=="Nam","reload reads edited profile through DAO");
            check((decimal)Scalar("SELECT salary FROM EMPLOYEE WHERE email=@email",("@email",tag+"@example.test"))==23456789.12m,"independent SQL confirms updated salary");
            check(F<NumericUpDown>(form,"oLuong").Minimum==0,"GUI prevents negative salary entry");
            F<TextBox>(form,"oDiaChi").Text=new string('x',256);
            check(Dialogs(()=>Click(form,"Cập nhật")).Contains("Địa chỉ"),"GUI rejects oversized address with visible validation");
            check((string)Scalar("SELECT address FROM EMPLOYEE WHERE email=@email",("@email",tag+"@example.test"))=="Địa chỉ đã sửa Đà Nẵng","invalid GUI edit leaves saved address unchanged");
            Call(form,"XoaDuLieuNhap",false);
            list.Items.Cast<ListViewItem>().Single(x=>((NhanVienDTO)x.Tag!).Email==legacy.Email).Selected=true;Application.DoEvents();
            check(!F<CheckBox>(form,"coLuong").Checked&&F<ComboBox>(form,"oGioiTinh").SelectedIndex==0&&F<TextBox>(form,"oDiaChi").Text=="","legacy NULL profile remains unknown in GUI");form.Close();
        }
        int employeeCount=(int)Scalar("SELECT COUNT(*) FROM EMPLOYEE");
        legacy.Luong=-1;check(bus.ThemNhanVien(legacy)?.Contains("Lương")==true,"BUS rejects negative salary before SQL");legacy.Luong=null;legacy.GioiTinh="invalid";
        check(bus.ThemNhanVien(legacy)?.Contains("Giới tính")==true,"BUS rejects unsupported gender");check((int)Scalar("SELECT COUNT(*) FROM EMPLOYEE")==employeeCount,"rejected employee inputs create no SQL rows");
        string evidence=Environment.GetEnvironmentVariable("FLIGHTBOOKING_ACCEPTANCE_EVIDENCE")??Path.Combine(Path.GetTempPath(),"BookingFlight-Acceptance",tag);Directory.CreateDirectory(evidence);
        string[] Row(int i)=>[tag+" KH "+i,Phone(i),tag+i+"@example.test","01/02/2000","Nam","00"+digits+i.ToString("D4")];
        string FileFor(string name,string[] row1,string[] row2)
        {
            string path=Path.Combine(evidence,tag+"-"+name+".xls");XuatNhapDuLieuBUS.TaoMauKhachHang(path);
            using(var input=File.OpenRead(path))using(var book=new HSSFWorkbook(input)){var sheet=book.GetSheetAt(0);foreach(var (index,values) in new[]{(1,row1),(4,row2)}){var row=sheet.CreateRow(index);for(int i=0;i<values.Length;i++)row.CreateCell(i).SetCellValue(values[i]);}using var output=File.Create(path+".new");book.Write(output,true);}File.Move(path+".new",path,true);return path;
        }
        using(var form=new QuanLyKhachHangForm())
        {
            form.Show(host);Application.DoEvents();int before=(int)Scalar("SELECT COUNT(*) FROM CUSTOMER");
            string valid=FileFor("valid",Row(1),Row(2));
            Dialogs(()=>Call(form,"XuLyNhapExcel",valid));
            check((int)Scalar("SELECT COUNT(*) FROM CUSTOMER")==before+2,"valid XLS import saves both rows through GUI/BUS/DAO");
            check((string)Scalar("SELECT id_passport_number FROM CUSTOMER WHERE email=@email",("@email",Row(1)[2]))==Row(1)[5]&&(string)Scalar("SELECT phone FROM CUSTOMER WHERE email=@email",("@email",Row(1)[2]))==Row(1)[1],"independent SQL preserves leading-zero document and phone");
            Call(form,"TaiDanhSach");check(F<ListView>(form,"danhSach").Items.Cast<ListViewItem>().Count(x=>((KhachHangDTO)x.Tag!).Email.StartsWith(tag))==2,"GUI reload displays persisted XLS customers");
            void Reject(string name,string[] first,string[] second,int col)
            {
                int start=(int)Scalar("SELECT COUNT(*) FROM CUSTOMER");string file=FileFor(name,first,second);
                string message=Dialogs(()=>Call(form,"XuLyNhapExcel",file));Console.WriteLine("IMPORT_EVIDENCE "+name+": "+message);
                check(message.Contains("5")&&message.Contains("cột "+col),name+" reports actual Excel row 5 and column "+col);
                check((int)Scalar("SELECT COUNT(*) FROM CUSTOMER")==start,name+" leaves entire SQL batch unchanged");
                check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM CUSTOMER WHERE email=@email",("@email",first[2])))==0,name+" never leaves valid first row partially saved");
            }
            var missing=Row(4);missing[0]="";Reject("missing-required",Row(3),missing,1);
            var email=Row(6);email[2]="invalid-email";Reject("invalid-email",Row(5),email,3);
            var date=Row(8);date[3]="31/02/2000";Reject("invalid-date",Row(7),date,4);
            var doc=Row(10);doc[5]=Row(9)[5];Reject("duplicate-in-file",Row(9),doc,6);
            var duplicate=Row(12);duplicate[1]=Row(1)[1];Reject("duplicate-in-database-rollback",Row(11),duplicate,2);
            Console.WriteLine($"SQL_EVIDENCE customers={Scalar("SELECT COUNT(*) FROM CUSTOMER")} fake_tag={tag} evidence={evidence}");form.Close();
        }
        Console.WriteLine("Only labelled acceptance rows retained in "+Target+"; no cleanup DELETE and no Final DML.");
    }
    static string Dialogs(Action action)
    {
        var seen=new HashSet<IntPtr>();var messages=new List<string>();
        using var timer=new System.Windows.Forms.Timer{Interval=40};
        timer.Tick+=(_,_)=>EnumWindows((window,_)=>
        {
            GetWindowThreadProcessId(window,out uint pid);var klass=new StringBuilder(128);GetClassName(window,klass,128);
            if(pid!=Environment.ProcessId||klass.ToString()!="#32770"||!IsWindowVisible(window))return true;
            if(seen.Add(window))EnumChildWindows(window,(child,_)=>{var type=new StringBuilder(128);GetClassName(child,type,128);if(type.ToString()=="Static"){var text=new StringBuilder(4000);GetWindowText(child,text,4000);if(text.Length>0)messages.Add(text.ToString());}return true;},IntPtr.Zero);
            IntPtr button=GetDlgItem(window,6);if(button==IntPtr.Zero)button=GetDlgItem(window,1);if(button!=IntPtr.Zero)SendMessage(button,0x00F5,IntPtr.Zero,IntPtr.Zero);return true;
        },IntPtr.Zero);
        timer.Start();try{action();}finally{timer.Stop();}return string.Join("\n",messages);
    }
    delegate bool EnumProc(IntPtr hwnd,IntPtr param);
    [DllImport("user32.dll")]static extern bool EnumWindows(EnumProc callback,IntPtr param);
    [DllImport("user32.dll")]static extern bool EnumChildWindows(IntPtr parent,EnumProc callback,IntPtr param);
    [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr hwnd,StringBuilder text,int max);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(IntPtr hwnd,StringBuilder text,int max);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("user32.dll")]static extern IntPtr GetDlgItem(IntPtr hwnd,int id);
    [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hwnd,uint msg,IntPtr a,IntPtr b);
}
