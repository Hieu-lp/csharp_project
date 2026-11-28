using System.ComponentModel;
using System.Reflection;
using FlightBooking.DTO;
using FlightBooking.WinForms;

// Pure GUI fixtures: detach automatic Load reads before showing either form.
internal static class InvoiceChartLayoutChecks
{
    static T F<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o)!;
    static IEnumerable<Control> All(Control c){foreach(Control x in c.Controls){yield return x;foreach(var y in All(x))yield return y;}}
    static void Call(object o,string n,params object[] args)=>o.GetType().GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(o,args);
    static void DetachLoad(Form form)
    {
        object key=typeof(Form).GetField("s_loadEvent",BindingFlags.Static|BindingFlags.NonPublic)?.GetValue(null)??throw new Exception("Cannot detach Load safely; no form shown.");
        var events=(EventHandlerList)typeof(Component).GetProperty("Events",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(form)!;
        var handler=events[key]??throw new Exception("Expected automatic Load handler");events.RemoveHandler(key,handler);
    }
    public static Task Run(Form host,Action<bool,string> check)
    {
        string dir=Environment.GetEnvironmentVariable("FLIGHTBOOKING_LAYOUT_EVIDENCE")??Path.Combine(Path.GetTempPath(),"BookingFlight-InvoiceChart-Layout");Directory.CreateDirectory(dir);
        void Shot(Control page,string name){using var bmp=new Bitmap(page.Width,page.Height);page.DrawToBitmap(bmp,new Rectangle(Point.Empty,page.Size));bmp.Save(Path.Combine(dir,name+".png"));}
        using(var page=new QuanLyHoaDonForm{TopLevel=false,FormBorderStyle=FormBorderStyle.None,Dock=DockStyle.Fill,MinimumSize=Size.Empty})
        {
            DetachLoad(page);host.Controls.Add(page);page.Show();Application.DoEvents();
            var filter=All(page).Single(x=>x.Name=="BoLocHoaDon");var toggle=All(page).OfType<CheckBox>().Single(x=>x.Name=="MoLocHoaDon");var split=All(page).OfType<SplitContainer>().Single(x=>x.Name=="ChiaHoaDon");
            var master=F<ListView>(page,"danhSachHoaDon");var tickets=F<ListView>(page,"danhSachChiTiet");var values=F<Dictionary<string,Label>>(page,"thongTinHoaDon");
            check(F<Label>(page,"lblThongTinChon").Visible&&!F<Button>(page,"nutThanhToan").Enabled,"empty invoice frame is visible with disabled record actions");
            var hd=new HoaDonDTO{MaHoaDon=101,MaDatVe=202,NgayHoaDon=new(2025,12,1,8,30,0),TenKhachHang="Khách kiểm thử giao diện Nguyễn Thị Minh Anh",DienThoaiKhachHang="0900000000",EmailKhachHang="nguyen.thi.minh.anh.kiem.thu.giao.dien@example.test",TongTienGoc=3500000,TienGiam=100000,TienThue=0,TongTien=3400000,TrangThai="UNPAID",TenNhanVien="WEB · không nhân viên"};
            for(int i=0;i<25;i++)master.Items.Add(new ListViewItem([(101+i).ToString(),"202","3.500.000","3.400.000","01/12/2025","Khách kiểm thử","0900000000","UNPAID"]));
            Call(page,"HienThiThongTinHoaDon",hd);
            tickets.Items.Add(new ListViewItem(["1","123","1A","Economy","Hành khách kiểm thử","001234567890","3.500.000","3.500.000"]));
            foreach(var size in new[]{new Size(1220,820),new Size(1040,650),new Size(900,640)})
            {
                host.ClientSize=size;Application.DoEvents();
                int filterBottom=filter.RectangleToScreen(filter.ClientRectangle).Bottom;
                int gap=split.RectangleToScreen(split.ClientRectangle).Top-filterBottom;
                Console.WriteLine($"LAYOUT {size}: filter={filter.Height}, gap={gap}, master={master.Height}, tickets={tickets.Height}");
                check(gap is >=8 and <=12,"invoice list starts 8–12px below filter at "+size);
                int closed=split.Top;toggle.Checked=true;Application.DoEvents();check(split.Top>closed,"advanced filter expands only when opened at "+size);toggle.Checked=false;Application.DoEvents();check(Math.Abs(split.Top-closed)<=1,"closing advanced filter reclaims full height at "+size);
                var frame=All(page).OfType<GroupBox>().Single(x=>x.Name=="ChiTietHoaDon");
                Shot(page,"invoice-"+size.Width);
                foreach(var pair in values) if(!frame.RectangleToScreen(frame.ClientRectangle).Contains(pair.Value.RectangleToScreen(pair.Value.ClientRectangle))) Console.WriteLine($"OUTSIDE {pair.Key} {pair.Value.RectangleToScreen(pair.Value.ClientRectangle)} frame={frame.RectangleToScreen(frame.ClientRectangle)}");
                check(values.Values.All(x=>frame.RectangleToScreen(frame.ClientRectangle).Contains(x.RectangleToScreen(x.ClientRectangle))),"all invoice values including status/channel fit inside information frame at "+size);
                check((TextRenderer.MeasureText(hd.EmailKhachHang,values["Email"].Font).Width<=values["Email"].MaximumSize.Width || values["Email"].Height>=page.Font.Height*2) && values["TrangThai"].Text.Contains("UNPAID"),"email fits or wraps without truncation and status retains explanatory text at "+size);
                check(tickets.Height>=90 && master.Height>=250,"invoice lists retain useful remaining height at "+size);
                var scroll=F<Panel>(page,"cuonChiTietHoaDon");
                var view=scroll.RectangleToScreen(scroll.ClientRectangle);
                Console.WriteLine($"DETAIL group={frame.Height} groupPreferred={frame.PreferredSize.Height} scroll={scroll.VerticalScroll.Visible} view={view} tickets={tickets.RectangleToScreen(tickets.ClientRectangle)}");
                check(view.Contains(values["TrangThai"].RectangleToScreen(values["TrangThai"].ClientRectangle)) && view.Contains(values["NhanVien"].RectangleToScreen(values["NhanVien"].ClientRectangle)),"status is actually visible in right viewport at "+size);
                if(size.Width>=1040)check(view.Contains(F<Button>(page,"nutThanhToan").RectangleToScreen(F<Button>(page,"nutThanhToan").ClientRectangle)) && view.Contains(F<Button>(page,"nutXuatPDF").RectangleToScreen(F<Button>(page,"nutXuatPDF").ClientRectangle)),"invoice actions are visible below information at "+size);
                Shot(page,"invoice-"+size.Width);
                scroll.ScrollControlIntoView(tickets);Application.DoEvents();
                check(view.IntersectsWith(tickets.RectangleToScreen(tickets.ClientRectangle)),"ticket table is accessible in the right viewport at "+size);
                scroll.AutoScrollPosition=Point.Empty;Application.DoEvents();
            }
            check(values["TongTien"].Font.Bold&&!values["Khach"].Font.Bold,"only total/status receive emphasis");
            hd.TrangThai="PAID";Call(page,"HienThiThongTinHoaDon",hd);check(!F<Button>(page,"nutThanhToan").Enabled&&!F<Button>(page,"nutHuyHoaDon").Enabled&&values["TrangThai"].Text.Contains("PAID"),"paid state updates fixed fields and keeps action conditions");
            Call(page,"BoChonHoaDon");check(values.Values.All(x=>x.Text=="")&&tickets.Items.Count==0&&F<Label>(page,"lblThongTinChon").Visible,"invalidated invoice selection clears all fields and tickets");
            host.Controls.Remove(page);
        }
        using(var chart=new BieuDoThongKe{Size=new(520,390),Font=new Font("Segoe UI",10)})
        {
            host.Controls.Add(chart);chart.Dock=DockStyle.None;chart.Size=new(520,390);chart.CreateControl();
            chart.GanDuLieu(new(){new("01/2026",20,0),new("12/2025",10,0),new("01/2025",5,0)});
            check(F<List<DiemBieuDoDTO>>(chart,"duLieu").Select(x=>x.Nhan).SequenceEqual(new[]{"01/2025","12/2025","01/2026"}),"month labels sort by actual date across year boundary");
            var method=typeof(BieuDoThongKe).GetMethod("DocKy",BindingFlags.Static|BindingFlags.NonPublic)!;
            var month=((DateTime?,string,string))method.Invoke(null,new object[]{"01/2025"})!;
            check(month.Item2=="T01\n2025"&&month.Item3=="Tháng 01/2025","narrow month label preserves both month and source year");
            chart.GanDuLieu(Enumerable.Range(0,24).Select(i=>new DiemBieuDoDTO(new DateTime(2025,1,1).AddMonths(i).ToString("MM/yyyy"),1000000+i,0)).ToList());
            Application.DoEvents();Shot(chart,"months-narrow");
            check(chart.AutoScrollMinSize.Width>chart.ClientSize.Width&&chart.HorizontalScroll.Visible,"many time groups enable horizontal scrolling at minimum readable group width");
            var regions=F<List<(RectangleF Vung,string Text)>>(chart,"vung");
            check(regions.Any(x=>x.Text.StartsWith("Tháng 01/2025 — Doanh thu PAID:")&&x.Text.EndsWith(" VND")),"hover region contains complete source month/year and paid amount");
            check(regions.All(x=>x.Vung.Bottom<chart.ClientSize.Height-chart.Font.Height-8),"time labels stay above footer");
            chart.AutoScrollPosition=new Point(chart.AutoScrollMinSize.Width,0);Application.DoEvents();Shot(chart,"months-scrolled");
            check(F<List<(RectangleF Vung,string Text)>>(chart,"vung").Any(x=>x.Text.Contains("2026")),"scrolling reaches the correct later year");
            chart.Size=new Size(1100,420);chart.GanDuLieu(Enumerable.Range(0,12).Select(i=>new DiemBieuDoDTO(new DateTime(2025,1,1).AddMonths(i).ToString("MM/yyyy"),1000000+i,0)).ToList());Shot(chart,"months-wide");
            check(!chart.HorizontalScroll.Visible,"wide month chart has room for full MM/yyyy labels");
            chart.Size=new Size(520,390);chart.TheoQuy=true;
            chart.GanDuLieu(new(){new("Q1/2026",20,0),new("Q4/2025",10,0)});Shot(chart,"quarters");
            check(F<List<DiemBieuDoDTO>>(chart,"duLieu")[0].Nhan=="Q4/2025","quarter labels sort chronologically");
            chart.TieuDe="Doanh thu PAID theo năm · VND";chart.GanDuLieu(new(){new("2026",20,0),new("2025",10,0)});Shot(chart,"years");
            check(F<List<DiemBieuDoDTO>>(chart,"duLieu")[0].Nhan=="2025","year labels use full source year");host.Controls.Remove(chart);
        }
        using(var page=new ThongKeDoanhThuForm{TopLevel=false,Dock=DockStyle.Fill})
        {
            DetachLoad(page);host.ClientSize=new Size(1140,740);host.Controls.Add(page);page.Show();Application.DoEvents();
            var data=new ThongKeDoanhThuDTO{TheoNam=new(){new(){Nam=2025,DoanhThu=10},new(){Nam=2026,DoanhThu=20}},TheoThoiGian=new(){new(){Nam=2025,Thang=12,Quy=4,DoanhThu=10},new(){Nam=2026,Thang=1,Quy=1,DoanhThu=20}}};
            page.GetType().GetField("duLieu",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(page,data);page.GetType().GetField("boLocDaTai",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(page,new BoLocThongKeDTO());
            F<ComboBox>(page,"kyCot").SelectedIndex=2;Application.DoEvents();
            check(F<List<DiemBieuDoDTO>>(F<BieuDoThongKe>(page,"cot"),"duLieu").Select(x=>x.Nhan).SequenceEqual(new[]{"2025","2026"}),"year view binds existing annual data without current-year substitution");
            check(F<List<DiemBieuDoDTO>>(F<BieuDoThongKe>(page,"cot"),"duLieu").Sum(x=>x.GiaTri)==30,"displaying years preserves existing revenue values");host.Controls.Remove(page);
        }
        Console.WriteLine("No SQL connection, account operation or CRUD invoked. GUI fixtures: "+dir);return Task.CompletedTask;
    }
}
