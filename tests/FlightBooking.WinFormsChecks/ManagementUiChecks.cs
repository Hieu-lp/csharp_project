using System.Collections;
using System.Reflection;
using FlightBooking.BUS;
using FlightBooking.DAO;
using FlightBooking.DTO;
using FlightBooking.WinForms;
using Microsoft.Data.SqlClient;

internal static class ManagementUiChecks
{
    static T F<T>(object o, string n) => (T)o.GetType().GetField(n, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(o)!;
    static IEnumerable<Control> All(Control c) { foreach (Control x in c.Controls) { yield return x; foreach (var y in All(x)) yield return y; } }
    static void Invoke(object o, string n) => o.GetType().GetMethod(n, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(o, null);
    public static async Task Run(Form host, Action<bool,string> check)
    {
        string cs = MyConnection.DocChuoiKetNoi() ?? throw new Exception("Missing configuration");
        if (new SqlConnectionStringBuilder(cs).InitialCatalog != "FlightBooking_Final") throw new Exception("Read only Final checks");
        using var sql = new MyConnection(cs).Open();
        using var marker = new SqlCommand("SELECT COUNT(*) FROM sys.extended_properties WHERE class=0 AND name='BookingFlight.FinalDemo'", sql);
        if (Convert.ToInt32(marker.ExecuteScalar()) != 1) throw new Exception("Final marker missing");
        object Scalar(string q) { using var cmd = new SqlCommand(q, sql); return cmd.ExecuteScalar()!; }
        int bookings = (int)Scalar("SELECT COUNT(*) FROM BOOKING"), tickets = (int)Scalar("SELECT COUNT(*) FROM TICKET");
        using (var typed = new GiaTriLoc())
        {
            typed.GanKieu("Ngày lập", null); typed.Text = "28/11/2026";
            check(typed.Text == "28/11/2026", "date filter uses exact day month and year");
            typed.GanKieu("Tổng tiền", null); typed.Text = "1.000,50";
            check(decimal.Parse(typed.Text) == 1000.50m && !GiaTriLoc.PhepHopLe("Tổng tiền", false).Contains("chứa"), "money filter preserves cents and restricts operators");
            typed.GanKieu("Trạng thái", new[] { "PAID", "UNPAID" }); typed.Text = "PAID";
            check(typed.Text=="PAID" && GiaTriLoc.PhepHopLe("Trạng thái", true).SequenceEqual(new[]{"=","<>"}), "enum filter only permits actual choices and equality");
        }
        host.ClientSize = new Size(1220, 820);
        void Mount(Form form) { form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.Dock = DockStyle.Fill; host.Controls.Add(form); form.Show(); Application.DoEvents(); }
        void Shot(Control page, string name)
        {
            if (Environment.GetEnvironmentVariable("FLIGHTBOOKING_MANAGEMENT_EVIDENCE") is not string path) return;
            Directory.CreateDirectory(path); using var bmp = new Bitmap(page.Width, page.Height); page.DrawToBitmap(bmp, new Rectangle(Point.Empty, page.Size)); bmp.Save(Path.Combine(path, name + ".png"));
        }
        using (var page = new TrangQuanLy(new QuanLyBUS(), LoaiDanhMuc.HangVe))
        {
            host.Controls.Add(page); await page.DamBaoDaTai(); Application.DoEvents();
            var master = F<ListView>(page, "list"); var child = F<ListView>(page, "children");
            check(master.Items.Count == 3 && master.Items.Cast<ListViewItem>().Select(i => i.Text).Distinct().Count() == 3, "fare summary has exactly three distinct actual classes");
            foreach (ListViewItem item in master.Items)
            {
                item.Selected = true; Application.DoEvents();
                string name = item.Text;
                check(child.Items.Count == F<ArrayList>(page, "fares").Cast<HangVeDTO>().Count(x => x.TenHangVe == name) && child.Items.Cast<ListViewItem>().All(x => ((HangVeDTO)x.Tag!).TenHangVe == name), "fare class shows every related per-flight price: " + name);
                child.Items[0].Selected = true; Application.DoEvents();
                var fare = (HangVeDTO)child.Items[0].Tag!;
                check(F<Dictionary<string,Control>>(page,"fields")["id"].Text == fare.MaHangVe.ToString(), "selecting per-flight fare displays exact record");
            }
            check(master.Items.Cast<ListViewItem>().Sum(i => decimal.Parse(i.SubItems[2].Text)) == (decimal)Scalar("SELECT COALESCE(SUM(total_amount),0) FROM INVOICE WHERE status='PAID'"), "fare allocations reconcile to independent paid-invoice SQL");
            Shot(page, "fare-details");
            host.ClientSize = new Size(1040, 650); Application.DoEvents(); check(child.Height > 80 && master.Height > 80, "fare list and details remain usable after resize");
            host.Controls.Remove(page); host.ClientSize = new Size(1220, 820);
        }
        using (var page = new TrangQuanLy(new QuanLyBUS(), LoaiDanhMuc.ChuyenBay))
        {
            host.Controls.Add(page); await page.DamBaoDaTai();
            var list = F<ListView>(page,"list");
            int flight = Convert.ToInt32(Scalar("SELECT TOP(1) flight_id FROM TICKET ORDER BY ticket_id DESC"));
            list.Items.Cast<ListViewItem>().Single(i => ((QuanLyChuyenBayDTO)i.Tag!).ChuyenBay.MaChuyenBay == flight).Selected = true; Application.DoEvents();
            var passengers = F<ListView>(page,"hanhKhach");
            check(passengers.Items.Count == (int)Scalar("SELECT COUNT(*) FROM TICKET WHERE flight_id=" + flight) && passengers.Items.Cast<ListViewItem>().Select(i=>i.Text).Distinct().Count() == passengers.Items.Count,"flight passenger list has exactly one row per actual ticket");
            check(decimal.Parse(F<Dictionary<string,Control>>(page,"fields")["revenue"].Text) == (decimal)Scalar("SELECT COALESCE(SUM(i.total_amount),0) FROM INVOICE i JOIN BOOKING b ON b.booking_id=i.booking_id WHERE i.status='PAID' AND b.flight_id=" + flight),"flight detail revenue uses historical PAID invoices");
            check(passengers.Visible, "passengers appear immediately without selecting a detail tab"); Shot(page,"flight-passengers");
            await page.TaiLaiDuLieu(); check(passengers.Items.Count == 0 && F<Dictionary<string,Control>>(page,"fields")["id"].Text == "", "reload clears stale flight and passenger detail");
            host.Controls.Remove(page);
        }
        using (var page = new QuanLyVeForm())
        {
            Mount(page); var list = F<ListView>(page,"danhSach"); var scope = F<ComboBox>(page,"chonChuyen");
            check(list.Items.Count == 0 && scope.Items.Count > 0,"ticket screen loads flights without loading all tickets");
            scope.SelectedIndex = 0; Application.DoEvents(); int flight = (int)scope.SelectedValue!;
            check(list.Items.Count == (int)Scalar("SELECT COUNT(*) FROM TICKET WHERE flight_id="+flight),"selecting flight scopes tickets through DAO");
            var advanced = F<BoLocNangCao>(page,"locNangCao");
            F<ComboBox[]>(advanced,"truong")[0].SelectedItem = "Hạng vé|TenHangVe";
            F<GiaTriLoc[]>(advanced,"giaTri")[0].Text = "Economy";
            F<Button>(page,"nutTaiLai").PerformClick();
            check(F<GiaTriLoc[]>(advanced,"giaTri")[0].Text=="Economy", "reload retains selected fare-filter value");
            check((int)scope.SelectedValue! == flight && list.Items.Cast<ListViewItem>().All(i=>((VeMayBayDTO)i.Tag!).MaChuyenBay==flight),"ticket reload preserves flight scope");
            if(list.Items.Count>0){list.Items[0].Selected=true;Application.DoEvents(); check(F<TextBox>(page,"oMaVe").Text == list.Items[0].Text,"ticket selection updates fixed detail");}
            scope.SelectedIndex = scope.Items.Count-1; Application.DoEvents(); check(F<TextBox>(page,"oMaVe").Text=="","changing flight clears ticket detail");
            All(page).OfType<Button>().Single(b=>b.Text=="Hiện tất cả").PerformClick(); check(list.Items.Count==tickets,"explicit all mode loads all tickets");
            var data = new ArrayList(list.Items.Cast<ListViewItem>().Take(2).Select(i=>i.Tag).ToArray());
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".xls");
            try{XuatNhapDuLieuBUS.XuatExcelVe(data,path);check(XuatNhapDuLieuBUS.DocExcel(path).Count==data.Count+1,"ticket XLS export contains exactly supplied filtered scope");}finally{File.Delete(path);}
            Shot(page,"ticket-scope"); page.Close();host.Controls.Remove(page);
        }
        using (var page = new QuanLyKhachHangForm())
        {
            Mount(page); int customer=(int)Scalar("SELECT TOP(1) customer_id FROM BOOKING ORDER BY booking_id DESC");
            var list=F<ListView>(page,"danhSach"); list.Items.Cast<ListViewItem>().Single(i=>((KhachHangDTO)i.Tag!).MaKhachHang==customer).Selected=true;Application.DoEvents();
            var history=F<ListView>(page,"lichSu"); check(history.Items.Count==(int)Scalar("SELECT COUNT(*) FROM BOOKING b JOIN BOOKING_DETAIL d ON d.booking_id=b.booking_id WHERE b.customer_id="+customer),"contact history is scoped by booking customer, not passenger identity");
            check(F<Label>(page,"nhanLichSu").Text.Contains("Khách đặt"),"customer history explicitly distinguishes booking contact");
            Shot(page,"customer-history"); Invoke(page,"TaiDanhSach");check(history.Items.Count==0,"customer reload clears previous history");page.Close();host.Controls.Remove(page);
        }
        using (var page=new QuanLyNhanVienForm())
        {
            Mount(page); var list=F<ListView>(page,"danhSach");list.Items[0].Selected=true;Application.DoEvents();
            var dto=(NhanVienDTO)list.Items[0].Tag!;check(dto.Luong==null && !F<CheckBox>(page,"coLuong").Checked && F<ComboBox>(page,"oGioiTinh").SelectedIndex==0,"legacy employees retain unknown salary and gender");
            Shot(page,"employee-details");page.Close();host.Controls.Remove(page);
        }
        using(var page=new QuanLyHoaDonForm())
        {
            Mount(page);var list=F<ListView>(page,"danhSachHoaDon");var detail=F<ListView>(page,"danhSachChiTiet");
            check(F<Label>(page,"lblThongTinChon").Text=="Chọn một bản ghi để xem chi tiết","invoice detail exists before selection");
            list.Items[0].Selected=true;Application.DoEvents();var hd=(HoaDonDTO)list.Items[0].Tag!;
            check(list.RectangleToScreen(list.ClientRectangle).Right<=detail.RectangleToScreen(detail.ClientRectangle).Left,"invoice list is left of fixed detail");
            check(detail.Items.Count==(int)Scalar("SELECT COUNT(*) FROM INVOICE_DETAIL WHERE invoice_id="+hd.MaHoaDon),"invoice selection loads exact ticket lines");
            check(F<Dictionary<string,Label>>(page,"thongTinHoaDon")["GiamThue"].Text.Contains("VND") && F<Dictionary<string,Label>>(page,"thongTinHoaDon")["TrangThai"].Text.Contains(hd.TrangThai),"hidden master fields remain present in fixed detail");
            check(list.Columns.IndexOfKey("TamTinh")<list.Columns.IndexOfKey("KhachHang") && !list.Columns.ContainsKey("Thue") && !list.Columns.ContainsKey("NhanVien"),"invoice master column order and visibility follow requested layout");
            check(F<Button>(page,"nutThanhToan").Enabled==(hd.TrangThai=="UNPAID"),"invoice action state matches selected status");
            Shot(page,"invoice-details");host.ClientSize=new Size(1040,650);Application.DoEvents();Shot(page,"invoice-small"); Console.WriteLine($"Invoice small detail: {detail.Width}x{detail.Height}");check(detail.Width>200 && detail.Height>100,"invoice detail keeps usable area on smaller window");
            Invoke(page,"TaiDanhSach");check(detail.Items.Count==0 && !F<Button>(page,"nutXuatPDF").Enabled,"invoice reload clears detail and disables record actions");page.Close();host.Controls.Remove(page);
        }
        check((int)Scalar("SELECT COUNT(*) FROM BOOKING")==bookings && (int)Scalar("SELECT COUNT(*) FROM TICKET")==tickets,"GUI checks preserve booking and ticket counts");
    }
}
