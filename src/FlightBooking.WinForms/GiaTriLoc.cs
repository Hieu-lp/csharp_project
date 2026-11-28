using System.ComponentModel;
using System.Globalization;

namespace FlightBooking.WinForms;

// Một ô lọc có kiểu; giá trị vẫn truyền DTO sang BUS để kiểm tra và so sánh.
public sealed class GiaTriLoc : UserControl
{
    private readonly TextBox chuoi = new() { Dock = DockStyle.Fill };
    private readonly ComboBox chon = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker ngay = new() { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true, Checked = false };
    private readonly NumericUpDown so = new() { Dock = DockStyle.Fill, Minimum = 0, Maximum = 9999999999999999.99m, ThousandsSeparator = true };
    private readonly CheckBox dungSo = new() { Dock = DockStyle.Left, Text = "Lọc", Width = 55, AccessibleName = "Dùng giá trị số" };
    private readonly Panel khungSo = new() { Dock = DockStyle.Fill };
    private Control? hienTai;
    public GiaTriLoc()
    {
        Height = 32; MinimumSize = new Size(100, 30);
        khungSo.Controls.Add(so); khungSo.Controls.Add(dungSo);
        dungSo.CheckedChanged += (_, _) => so.Enabled = dungSo.Checked; so.Enabled = false;
        Controls.AddRange([chuoi, chon, ngay, khungSo]); GanKieu("", null);
        foreach (var c in new Control[] { chuoi, chon, ngay, so }) c.KeyDown += (_, e) => OnKeyDown(e);
    }
    public void GanKieu(string truong, IEnumerable<string>? luaChon)
    {
        string nhan = truong.Split('|')[0]; AccessibleName = nhan;
        var ds = luaChon?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToArray();
        bool laNgay = nhan.StartsWith("Ngày") || nhan is "Bắt đầu" or "Kết thúc";
        bool laSo = nhan.Contains("giá", StringComparison.OrdinalIgnoreCase) || nhan.Contains("tiền", StringComparison.OrdinalIgnoreCase) || nhan.Contains("lương", StringComparison.OrdinalIgnoreCase) || nhan.Contains("ghế", StringComparison.OrdinalIgnoreCase) && nhan != "Ghế" || nhan is "Giá" or "Đã bán" or "Hành lý" or "Số vé" or "Doanh thu" or "Tỷ lệ" or "Giới hạn" or "Đã dùng";
        hienTai = ds != null ? chon : laNgay ? ngay : laSo ? khungSo : chuoi;
        if (ds != null) { chon.Items.Clear(); chon.Items.Add(""); chon.Items.AddRange(ds); chon.SelectedIndex = 0; }
        so.DecimalPlaces = nhan is "Hành lý" or "Số vé" or "Tổng ghế" or "Đã bán" or "Còn ghế" ? 0 : 2;
        chuoi.PlaceholderText = nhan;
        foreach (Control c in Controls) c.Visible = c == hienTai;
        Text = "";
    }
    [System.Diagnostics.CodeAnalysis.AllowNull]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string Text
    {
        get => hienTai == ngay ? (ngay.Checked ? ngay.Value.ToString("dd/MM/yyyy") : "") : hienTai == khungSo ? (dungSo.Checked ? so.Value.ToString(CultureInfo.GetCultureInfo("vi-VN")) : "") : hienTai == chon ? chon.Text : chuoi.Text;
        set
        {
            if (chuoi == null) return;
            chuoi.Text = value;
            if (string.IsNullOrEmpty(value)) { ngay.Checked = false; dungSo.Checked = false; chon.SelectedIndex = chon.Items.Count > 0 ? 0 : -1; return; }
            if (hienTai == chon) chon.SelectedItem = value;
            else if (hienTai == ngay && DateTime.TryParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) { ngay.Value = date; ngay.Checked = true; }
            else if (hienTai == khungSo && decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("vi-VN"), out var number) && number >= so.Minimum && number <= so.Maximum) { so.Value = number; dungSo.Checked = true; }
        }
    }
    public void Clear() => Text = "";
    public static string[] PhepHopLe(string nhan, bool luaChon) => luaChon || nhan.StartsWith("Mã") || nhan == "Chuyến" ? ["=", "<>"] : nhan.StartsWith("Ngày") || nhan.Contains("giá", StringComparison.OrdinalIgnoreCase) || nhan.Contains("tiền", StringComparison.OrdinalIgnoreCase) || nhan.Contains("lương", StringComparison.OrdinalIgnoreCase) || nhan is "Giá" or "Tổng ghế" or "Đã bán" or "Còn ghế" or "Doanh thu" or "Hành lý" or "Số vé" ? ["=", "<>", ">", ">=", "<", "<="] : ["chứa", "=", "<>"];
}
