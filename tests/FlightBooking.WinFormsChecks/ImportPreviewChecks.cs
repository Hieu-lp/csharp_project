using FlightBooking.BUS;
using NPOI.HSSF.UserModel;

// Parser acceptance only: never creates a DAO, connection, or SQL row.
internal static class ImportPreviewChecks
{
    public static void Run(Action<bool,string> check)
    {
        string dir=Environment.GetEnvironmentVariable("FLIGHTBOOKING_ACCEPTANCE_EVIDENCE")??Path.Combine(Path.GetTempPath(),"BookingFlight-ImportPreview");Directory.CreateDirectory(dir);
        string[] Row(int i)=>["Khách kiểm thử "+i,"009012345"+i,"khach"+i+"@example.test","01/02/2000","Nữ","00123456789"+i];
        string FileFor(string name,string[] first,string[] second)
        {
            string path=Path.Combine(dir,name+".xls");XuatNhapDuLieuBUS.TaoMauKhachHang(path);
            using(var input=File.OpenRead(path))using(var book=new HSSFWorkbook(input))
            {
                foreach(var (index,values) in new[]{(1,first),(4,second)}){var row=book.GetSheetAt(0).CreateRow(index);for(int i=0;i<values.Length;i++)row.CreateCell(i).SetCellValue(values[i]);}
                using var output=File.Create(path+".new");book.Write(output,true);
            }
            File.Move(path+".new",path,true);return path;
        }
        string good=FileFor("valid-leading-zero",Row(1),Row(2));var data=XuatNhapDuLieuBUS.DocKhachHangTuExcel(good);
        check(data.Count==2 && data[0].SoGiayTo=="001234567891" && data[0].DienThoai=="0090123451","parser preserves leading-zero documents and phones in valid real XLS");
        check(data[1].DongNguonExcel==5 && data[0].NgaySinh==new DateTime(2000,2,1),"parser retains actual physical Excel rows and day/month");
        void Reject(string name,string[] first,string[] second,int col)
        {
            string path=FileFor(name,first,second);List<FlightBooking.DTO.KhachHangDTO>? result=null;string? message=null;
            try{result=XuatNhapDuLieuBUS.DocKhachHangTuExcel(path);}catch(ArgumentException ex){message=ex.Message;}
            check(result==null && message!=null && message.Contains("5") && message.Contains("cột "+col),name+" rejects mixed valid/invalid file at physical row 5, column "+col);
            Console.WriteLine("PARSER_EVIDENCE "+name+": "+message);
        }
        var missing=Row(2);missing[0]="";Reject("missing-name",Row(1),missing,1);
        var email=Row(2);email[2]="not-email";Reject("invalid-email",Row(1),email,3);
        var date=Row(2);date[3]="31/02/2000";Reject("invalid-date",Row(1),date,4);
        var duplicate=Row(2);duplicate[1]=Row(1)[1];Reject("duplicate-phone",Row(1),duplicate,2);
        var paper=Row(2);paper[5]=Row(1)[5];Reject("duplicate-document",Row(1),paper,6);
        Console.WriteLine("Preview files retained: "+dir+"; SQL persistence/rollback remains a separate write test.");
    }
}
