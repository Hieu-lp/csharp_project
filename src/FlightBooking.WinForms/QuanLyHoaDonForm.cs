using System.Collections;
using FlightBooking.BUS;
using FlightBooking.DTO;

namespace FlightBooking.WinForms;

/// <summary>
/// Màn hình quản lý hóa đơn theo kiến trúc Master - Detail (Cha - Con) bằng 2 ListView.
/// Danh sách bên trái; chi tiết và vé thuộc hóa đơn ở bên phải.
/// </summary>
public sealed class QuanLyHoaDonForm : Form
{
    private readonly HoaDonBUS bus = new();
    private ArrayList danhSachGoc = new();
    private readonly BoLocNangCao locNangCao = new(["Mã hóa đơn|MaHoaDon", "Mã đặt vé|MaDatVe", "Ngày lập|NgayHoaDon", "Khách hàng|TenKhachHang", "Chuyến bay|MaChuyenBay", "Tổng tiền|TongTien", "Tiền giảm|TienGiam", "Số vé|SoLuongVe", "Trạng thái|TrangThai"]);
    private HoaDonDTO? hoaDonDangChon;

    // Vùng tìm kiếm
    private readonly TextBox oTimKiem = TaoONhap();
    private readonly ComboBox cboTrangThai = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Dock = DockStyle.Fill
    };
    private readonly Button nutTimKiem = TaoNut("Tìm kiếm");
    private readonly Button nutTaiLai = TaoNut("Tải lại");

    // Master: Danh sách hóa đơn
    private readonly ListView danhSachHoaDon = GiaoDien.TaoDanhSach();

    // Detail: Danh sách chi tiết vé
    private readonly ListView danhSachChiTiet = GiaoDien.TaoDanhSach();

    private readonly Label lblThongTinChon = new() { AutoSize = true, Text = "Chọn một bản ghi để xem chi tiết", ForeColor = GiaoDien.MauChuPhu, Margin = new Padding(0, 6, 0, 8) };
    private readonly Panel cuonChiTietHoaDon = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly Dictionary<string, Label> thongTinHoaDon = new();
    private readonly TableLayoutPanel bangThongTin = new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Margin = Padding.Empty };

    private readonly Label thongBao = new()
    {
        AutoSize = true,
        Text = "Sẵn sàng."
    };

    // Các nút thao tác nghiệp vụ
    private readonly Button nutThanhToan = TaoNut("Thanh toán (PAID)", chinh: true);
    private readonly Button nutHuyHoaDon = TaoNut("Hủy hóa đơn", canhBao: true);
    private readonly Button nutXuatPDF = TaoNut("Xuất PDF");
    private readonly Button nutXuatExcel = TaoNut("Xuất DS Excel");

    public QuanLyHoaDonForm()
    {
        Text = "Quản lý hóa đơn & Thanh toán";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 700);
        Size = new Size(1250, 820);
        Font = new Font("Segoe UI", 10F);
        BackColor = GiaoDien.MauNen;
        ForeColor = GiaoDien.MauChu;

        cboTrangThai.Items.AddRange(["Tất cả trạng thái", "UNPAID - Chưa thanh toán", "PAID - Đã thanh toán", "CANCELLED - Đã hủy"]);
        cboTrangThai.SelectedIndex = 0;

        TaoCotDanhSach();
        TaoBoCuc();
        GanSuKien();

        FormClosing += (_, suKien) => suKien.Cancel = !CoTheRoiTrang();
        Load += (_, _) => TaiDanhSach();

    }

    private void TaoBoCuc()
    {
        var khung = new TableLayoutPanel { Name = "KhungHoaDon", Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 4 };
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.Controls.Add(new Label { AutoSize = true, Text = "QUẢN LÝ HÓA ĐƠN & THANH TOÁN", Font = new Font(Font, FontStyle.Bold), Margin = new Padding(0, 0, 0, 10) }, 0, 0);

        var boLoc = new FlowLayoutPanel { Name = "BoLocHoaDon", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        Control timNhanh = TaoVungTimKiem(); timNhanh.Dock = DockStyle.None; timNhanh.Margin = Padding.Empty;
        var nangCao = new CheckBox { Name = "MoLocHoaDon", Text = "Tìm kiếm nâng cao", AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
        locNangCao.Dock = DockStyle.None; locNangCao.Visible = false;
        boLoc.Controls.AddRange([timNhanh, nangCao, locNangCao]);
        // Hàng AutoSize chỉ nhận chiều cao thực tế của các control đang hiện.
        void CanBoLoc()
        {
            int rong = Math.Max(280, khung.ClientSize.Width - khung.Padding.Horizontal);
            timNhanh.Width = rong; timNhanh.Height = timNhanh.GetPreferredSize(new Size(rong, 0)).Height;
            locNangCao.Width = rong;
            if (nangCao.Checked) locNangCao.Height = locNangCao.GetPreferredSize(new Size(rong, 0)).Height;
            boLoc.MaximumSize = new Size(rong, 0);
        }
        nangCao.CheckedChanged += (_, _) => { locNangCao.Visible = nangCao.Checked; CanBoLoc(); };
        khung.SizeChanged += (_, _) => CanBoLoc();
        khung.Controls.Add(boLoc, 0, 1);

        var chia = new SplitContainer { Name = "ChiaHoaDon", Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0), SplitterWidth = 8, Size = new Size(1200, 600), SplitterDistance = 480 };
        chia.Panel1.Controls.Add(danhSachHoaDon);
        var cuonPhai = cuonChiTietHoaDon;
        var phai = new TableLayoutPanel { Name = "NoiDungHoaDon", Dock = DockStyle.Top, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
        phai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        phai.RowStyles.Add(new RowStyle(SizeType.AutoSize)); phai.RowStyles.Add(new RowStyle(SizeType.AutoSize)); phai.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Control thongTin = TaoKhungThongTin(); phai.Controls.Add(thongTin, 0, 0);
        var nut = new FlowLayoutPanel { Name = "NutHoaDon", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 8, 0, 8) };
        nut.Controls.AddRange([nutThanhToan, nutHuyHoaDon, nutXuatPDF]); phai.Controls.Add(nut, 0, 1);
        phai.Controls.Add(danhSachChiTiet, 0, 2);
        cuonPhai.Controls.Add(phai); chia.Panel2.Controls.Add(cuonPhai);
        bool dangCanChiTiet = false;
        void CanChiTiet()
        {
            if (dangCanChiTiet) return; dangCanChiTiet = true;
            try
            {
            int rong = Math.Max(260, cuonPhai.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            foreach (Label giaTri in thongTinHoaDon.Values) giaTri.MaximumSize = new Size(Math.Max(120, rong - 168), 0);
            lblThongTinChon.MaximumSize = new Size(Math.Max(120, rong - 24), 0);
            if (hoaDonDangChon != null)
            {
                string email = hoaDonDangChon.EmailKhachHang;
                int at = email.IndexOf('@');
                if (at > 0 && TextRenderer.MeasureText(email, thongTinHoaDon["Email"].Font).Width > thongTinHoaDon["Email"].MaximumSize.Width)
                    email = email.Insert(at + 1, "\n");
                if (thongTinHoaDon["Email"].Text != email) thongTinHoaDon["Email"].Text = email;
            }
            bangThongTin.PerformLayout(); thongTin.PerformLayout();
            phai.Height = Math.Max(cuonPhai.ClientSize.Height, thongTin.GetPreferredSize(new Size(rong, 0)).Height + nut.GetPreferredSize(new Size(rong, 0)).Height + nut.Margin.Vertical + 100);
            cuonPhai.AutoScrollMinSize = new Size(0, phai.Height);
            }
            finally { dangCanChiTiet = false; }
        }
        cuonPhai.SizeChanged += (_, _) => CanChiTiet();
        bangThongTin.Layout += (_, _) => CanChiTiet();
        khung.Controls.Add(chia, 0, 2);
        thongBao.Margin = new Padding(0, 6, 0, 0); khung.Controls.Add(thongBao, 0, 3);
        Controls.Add(khung); CanBoLoc(); CanChiTiet(); BoChonHoaDon();
    }

    private Control TaoKhungThongTin()
    {
        var khung = new GroupBox { Name = "ChiTietHoaDon", Text = "CHI TIẾT HÓA ĐƠN", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.White, ForeColor = GiaoDien.MauChu, Padding = new Padding(10, 6, 10, 6), Margin = Padding.Empty };
        var noiDung = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Margin = Padding.Empty };
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        noiDung.RowCount = 2; noiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize)); noiDung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lblThongTinChon.VisibleChanged += (_, _) => noiDung.RowStyles[0] = new RowStyle(lblThongTinChon.Visible ? SizeType.AutoSize : SizeType.Absolute, 0);
        bangThongTin.VisibleChanged += (_, _) => noiDung.RowStyles[1] = new RowStyle(bangThongTin.Visible ? SizeType.AutoSize : SizeType.Absolute, 0);
        noiDung.Controls.Add(lblThongTinChon, 0, 0); noiDung.Controls.Add(bangThongTin, 0, 1);
        bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140)); bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (key, ten) in new[] { ("Ma", "HĐ / Booking"), ("Ngay", "Ngày lập"), ("Khach", "Khách đặt"), ("DienThoai", "Điện thoại"), ("Email", "Email"), ("TamTinh", "Tạm tính"), ("GiamThue", "Giảm / Thuế"), ("TongTien", "Tổng tiền"), ("TrangThai", "Trạng thái"), ("NhanVien", "Nhân viên") })
        {
            int row = bangThongTin.RowCount++; bangThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bangThongTin.Controls.Add(new Label { Text = ten, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Left, ForeColor = GiaoDien.MauChuPhu, Font = new Font(Font, FontStyle.Regular), Margin = new Padding(0, 2, 8, 2) }, 0, row);
            var giaTri = new Label { Name = "HoaDon_" + key, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, MaximumSize = new Size(400, 0), Font = new Font(Font, key is "TongTien" or "TrangThai" ? FontStyle.Bold : FontStyle.Regular), ForeColor = GiaoDien.MauChu, Margin = new Padding(0, 2, 0, 2), UseMnemonic = false };
            thongTinHoaDon.Add(key, giaTri); bangThongTin.Controls.Add(giaTri, 1, row);
        }
        khung.Controls.Add(noiDung); return khung;
    }

    private Control TaoVungTimKiem()
    {
        var vung = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 10)
        };

        vung.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Từ khóa:",
            Margin = new Padding(3, 9, 8, 3)
        });

        oTimKiem.Width = 180;
        oTimKiem.PlaceholderText = "Mã hóa đơn, mã đặt vé, khách hàng, SĐT...";
        vung.Controls.Add(oTimKiem);

        vung.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Trạng thái:",
            Margin = new Padding(12, 9, 8, 3)
        });
        cboTrangThai.Width = 160;
        vung.Controls.Add(cboTrangThai);

        vung.Controls.Add(nutTimKiem);
        vung.Controls.Add(nutTaiLai);
        vung.Controls.Add(nutXuatExcel);
        return vung;
    }

    private void TaoCotDanhSach()
    {
        foreach (var (key, label) in new[] { ("MaHoaDon", "Mã HĐ"), ("MaDatVe", "Booking"), ("TamTinh", "Tạm tính (VND)"), ("TongTien", "Tổng tiền (VND)"), ("NgayHoaDon", "Ngày lập"), ("KhachHang", "Khách đặt"), ("DienThoai", "Điện thoại"), ("TrangThai", "Trạng thái") })
            ThemCot(danhSachHoaDon, key, label, 12);

        // 2. Cột Detail (Chi tiết vé trong hóa đơn)
        ThemCot(danhSachChiTiet, "MaCT", "Mã CTHĐ", 8);
        ThemCot(danhSachChiTiet, "MaVe", "Mã vé", 8);
        ThemCot(danhSachChiTiet, "SoGhe", "Ghế", 8);
        ThemCot(danhSachChiTiet, "HangVe", "Hạng vé", 14);
        ThemCot(danhSachChiTiet, "HanhKhach", "Hành khách", 20);
        ThemCot(danhSachChiTiet, "CCCD", "Số CCCD/Hộ chiếu", 16);
        ThemCot(danhSachChiTiet, "DonGia", "Đơn giá (VNĐ)", 13);
        ThemCot(danhSachChiTiet, "ThanhTien", "Thành tiền (VNĐ)", 13);
    }

    private void ThemCot(ListView lv, string key, string ten, int phanTram)
    {
        var cot = lv.Columns.Add(key, ten);
        cot.Width = Math.Max(70, (Width * phanTram) / 100);
    }

    private void GanSuKien()
    {
        locNangCao.YeuCauTimKiem += (_,_) => ThucHienTimKiem();
        nutTimKiem.Click += (_, _) => ThucHienTimKiem();
        oTimKiem.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ThucHienTimKiem(); } };
        cboTrangThai.SelectedIndexChanged += (_, _) => ThucHienTimKiem();
        nutTaiLai.Click += (_, _) => TaiDanhSach();

        danhSachHoaDon.SelectedIndexChanged += (_, _) =>
        {
            if (danhSachHoaDon.SelectedItems.Count > 0 && danhSachHoaDon.SelectedItems[0].Tag is HoaDonDTO hd)
                ChonHoaDon(hd);
            else
                BoChonHoaDon();
        };

        nutThanhToan.Click += (_, _) => ThucHienThanhToan();
        nutHuyHoaDon.Click += (_, _) => ThucHienHuyHoaDon();
        nutXuatPDF.Click += (_, _) =>
        {
            if (hoaDonDangChon != null)
            {
                try
                {
                    var dayDu = bus.DocHoaDonTheoMa(hoaDonDangChon.MaHoaDon);
                    if (dayDu is null) throw new InvalidOperationException("Hóa đơn không còn tồn tại.");
                    InHoaDonPDF.InHoaDon(this, dayDu);
                }
                catch (Exception loi) { MessageBox.Show(this, loi.Message, "Không xuất được PDF", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        };
        nutXuatExcel.Click += (_, _) => ThucHienXuatExcel();
    }

    private void TaiDanhSach()
    {
        try
        {
            thongBao.ForeColor = GiaoDien.MauChuPhu;
            thongBao.Text = "Đang tải danh sách hóa đơn...";
            danhSachGoc = new ArrayList(); HienThiDanhSachHoaDon(danhSachGoc);
            danhSachGoc = bus.DocDSHoaDon();
            ThucHienTimKiem();
            thongBao.Text = $"Đã tải {danhSachGoc.Count} hóa đơn.";
        }
        catch (Exception ex)
        {
            thongBao.ForeColor = GiaoDien.MauLoi;
            thongBao.Text = $"Lỗi tải dữ liệu: {ex.Message}";
        }
    }

    private void ThucHienTimKiem()
    {
        string tuKhoa = oTimKiem.Text.Trim();
        string trangThai = cboTrangThai.SelectedIndex switch
        {
            1 => "UNPAID",
            2 => "PAID",
            3 => "CANCELLED",
            _ => "TAT_CA"
        };

        try
        {
            var ketQua = bus.TimKiemHoaDon(danhSachGoc, tuKhoa, trangThai);
            if (locNangCao.Visible) ketQua = bus.LocDanhSach(ketQua, locNangCao.DocDieuKien());
            HienThiDanhSachHoaDon(ketQua);
            thongBao.ForeColor = GiaoDien.MauChuPhu;
            thongBao.Text = $"Tìm thấy {ketQua.Count} hóa đơn phù hợp.";
        }
        catch (ArgumentException loi)
        {
            thongBao.ForeColor = Color.Firebrick;
            thongBao.Text = loi.Message;
        }
    }

    private void HienThiDanhSachHoaDon(IEnumerable nguon)
    {
        danhSachHoaDon.BeginUpdate();
        try
        {
            danhSachHoaDon.Items.Clear();
            foreach (object item in nguon)
            {
                if (item is not HoaDonDTO hd) continue;

                var dong = new ListViewItem(hd.MaHoaDon.ToString());
                dong.SubItems.Add(hd.MaDatVe.ToString());
                dong.SubItems.Add(hd.TongTienGoc.ToString("N2"));
                dong.SubItems.Add(hd.TongTien.ToString("N2"));
                dong.SubItems.Add(hd.NgayHoaDon.ToString("dd/MM/yyyy HH:mm"));
                dong.SubItems.Add(hd.TenKhachHang); dong.SubItems.Add(hd.DienThoaiKhachHang);
                dong.SubItems.Add(hd.TrangThai switch { "PAID" => "Đã thanh toán", "UNPAID" => "Chờ thanh toán", "CANCELLED" => "Đã hủy", _ => hd.TrangThai });

                if (hd.TrangThai == "PAID")
                    dong.ForeColor = Color.DarkGreen;
                else if (hd.TrangThai == "CANCELLED")
                    dong.ForeColor = Color.Gray;

                dong.Tag = hd;
                danhSachHoaDon.Items.Add(dong);
            }
        }
        finally
        {
            danhSachHoaDon.EndUpdate();
        }
        GiaoDien.CanCotDanhSach(danhSachHoaDon);
        BoChonHoaDon();
    }

    private void ChonHoaDon(HoaDonDTO hd)
    {
        if (hd.MaHoaDon <= 0) { BoChonHoaDon(); return; }
        HienThiThongTinHoaDon(hd);
        danhSachChiTiet.Items.Clear(); TaiChiTietHoaDon(hd.MaHoaDon);
    }

    private void HienThiThongTinHoaDon(HoaDonDTO hd)
    {
        cuonChiTietHoaDon.AutoScrollPosition = Point.Empty;
        hoaDonDangChon = hd; lblThongTinChon.Visible = false; bangThongTin.Visible = true;
        thongTinHoaDon["Ma"].Text = $"#{hd.MaHoaDon} / #{hd.MaDatVe}";
        thongTinHoaDon["Ngay"].Text = hd.NgayHoaDon.ToString("dd/MM/yyyy HH:mm");
        thongTinHoaDon["Khach"].Text = hd.TenKhachHang;
        thongTinHoaDon["DienThoai"].Text = hd.DienThoaiKhachHang;
        thongTinHoaDon["Email"].Text = hd.EmailKhachHang;
        thongTinHoaDon["TamTinh"].Text = $"{hd.TongTienGoc:N2} VND";
        thongTinHoaDon["GiamThue"].Text = $"{hd.TienGiam:N2} / {hd.TienThue:N2} VND";
        thongTinHoaDon["TongTien"].Text = $"{hd.TongTien:N2} VND";
        thongTinHoaDon["TrangThai"].Text = hd.TrangThai switch { "PAID" => "Đã thanh toán (PAID)", "UNPAID" => "Chờ thanh toán (UNPAID)", "CANCELLED" => "Đã hủy (CANCELLED)", _ => hd.TrangThai };
        thongTinHoaDon["TrangThai"].ForeColor = hd.TrangThai == "PAID" ? Color.DarkGreen : hd.TrangThai == "CANCELLED" ? GiaoDien.MauLoi : GiaoDien.MauChu;
        thongTinHoaDon["NhanVien"].Text = string.IsNullOrWhiteSpace(hd.TenNhanVien) ? (hd.MaNhanVien.HasValue ? "#" + hd.MaNhanVien : "Chưa có thông tin") : hd.TenNhanVien;
        nutThanhToan.Enabled = hd.TrangThai == "UNPAID"; nutHuyHoaDon.Enabled = hd.TrangThai == "UNPAID"; nutXuatPDF.Enabled = true;
    }

    private void BoChonHoaDon()
    {
        hoaDonDangChon = null; cuonChiTietHoaDon.AutoScrollPosition = Point.Empty;
        lblThongTinChon.Text = "Chọn một bản ghi để xem chi tiết"; lblThongTinChon.Visible = true;
        bangThongTin.Visible = false; foreach (Label value in thongTinHoaDon.Values) value.Text = "";
        lblThongTinChon.ForeColor = GiaoDien.MauChuPhu;
        nutThanhToan.Enabled = false;
        nutHuyHoaDon.Enabled = false;
        nutXuatPDF.Enabled = false;

        danhSachChiTiet.BeginUpdate();
        danhSachChiTiet.Items.Clear();
        danhSachChiTiet.EndUpdate();
    }

    private void TaiChiTietHoaDon(int maHoaDon)
    {
        try
        {
            var dsChiTiet = bus.DocChiTietHoaDon(maHoaDon);
            danhSachChiTiet.BeginUpdate();
            danhSachChiTiet.Items.Clear();

            foreach (object item in dsChiTiet)
            {
                if (item is not ChiTietHoaDonDTO ct) continue;

                var dong = new ListViewItem(ct.MaChiTietHoaDon.ToString());
                dong.SubItems.Add(ct.MaVe.ToString());
                dong.SubItems.Add(ct.SoGhe);
                dong.SubItems.Add(ct.TenHangVe);
                dong.SubItems.Add(ct.TenHanhKhach);
                dong.SubItems.Add(ct.SoGiayTo);
                dong.SubItems.Add(ct.DonGia.ToString("N2"));
                dong.SubItems.Add(ct.ThanhTien.ToString("N2"));

                dong.Tag = ct;
                danhSachChiTiet.Items.Add(dong);
            }
        }
        catch (Exception ex)
        {
            thongBao.ForeColor = GiaoDien.MauLoi;
            thongBao.Text = $"Lỗi tải chi tiết hóa đơn #{maHoaDon}: {ex.Message}";
            nutThanhToan.Enabled = nutHuyHoaDon.Enabled = nutXuatPDF.Enabled = false;
        }
        finally
        {
            danhSachChiTiet.EndUpdate();
            GiaoDien.CanCotDanhSach(danhSachChiTiet);
        }
    }

    private void ThucHienThanhToan()
    {
        if (hoaDonDangChon == null) return;

        var xacNhan = MessageBox.Show(this,
            $"Xác nhận thanh toán cho Hóa đơn #{hoaDonDangChon.MaHoaDon}?\nTổng số tiền: {hoaDonDangChon.TongTien:N2} VNĐ\nTrạng thái sẽ chuyển sang PAID và doanh thu được ghi nhận.",
            "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (xacNhan != DialogResult.Yes) return;

        try
        {
            string? loi = bus.ThanhToanHoaDon(hoaDonDangChon.MaHoaDon, hoaDonDangChon.TongTien);
            if (loi != null)
            {
                MessageBox.Show(this, loi, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, $"Thanh toán thành công cho hóa đơn #{hoaDonDangChon.MaHoaDon}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi thanh toán: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ThucHienHuyHoaDon()
    {
        if (hoaDonDangChon == null) return;

        var xacNhan = MessageBox.Show(this,
            $"Bạn có chắc chắn muốn hủy Hóa đơn #{hoaDonDangChon.MaHoaDon} (Mã đặt vé: {hoaDonDangChon.MaDatVe})?\nToàn bộ vé kèm theo sẽ bị hủy và hoàn trả ghế.",
            "Xác nhận hủy hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (xacNhan != DialogResult.Yes) return;

        try
        {
            string? loi = bus.HuyHoaDon(hoaDonDangChon.MaHoaDon);
            if (loi != null)
            {
                MessageBox.Show(this, loi, "Lỗi hủy hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(this, $"Đã hủy thành công hóa đơn #{hoaDonDangChon.MaHoaDon}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi hủy: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ThucHienXuatExcel()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel 97–2003 (*.xls)|*.xls",
            FileName = $"DanhSachHoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.xls"
        };
        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                XuatNhapDuLieuBUS.XuatExcelHoaDon(danhSachGoc, sfd.FileName);
                MessageBox.Show(this, "Xuất dữ liệu Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Lỗi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private static TextBox TaoONhap() => new()
    {
        Dock = DockStyle.Fill,
        Height = 30
    };

    private static Button TaoNut(string chuoi, bool chinh = false, bool canhBao = false) => new()
    {
        Text = chuoi,
        AutoSize = true,
        Height = 36,
        FlatStyle = FlatStyle.Flat,
        BackColor = chinh ? GiaoDien.MauChinh : Color.White,
        ForeColor = chinh ? Color.White : canhBao ? GiaoDien.MauLoi : GiaoDien.MauChu,
        Margin = new Padding(3, 3, 8, 3),
        Padding = new Padding(12, 2, 12, 2)
    };

    public bool CoTheRoiTrang() => true;
}
