using FlightBooking.DTO;
using System.Drawing.Drawing2D;
namespace FlightBooking.WinForms;
// Vẽ bằng WinForms/GDI+ sẵn có, không thêm dependency hoặc license.
public sealed class BieuDoThongKe : ScrollableControl
{
    [System.ComponentModel.DefaultValue(false)]
    public bool HinhTron { get; init; }
    [System.ComponentModel.DefaultValue(false)]
    public bool TheoQuy { get; set; }
    [System.ComponentModel.DefaultValue("")]
    public string TieuDe { get; set; } = "";
    [System.ComponentModel.DefaultValue("")]
    public string NhanTruc { get; set; } = "";
    private List<DiemBieuDoDTO> duLieu=new();
    private readonly ToolTip goiY=new();
    private readonly List<(RectangleF Vung,string Text)> vung=new();
    private readonly Color[] mau={Color.RoyalBlue,Color.SeaGreen,Color.DarkOrange,Color.MediumPurple,Color.Teal,Color.Crimson,Color.SlateGray};
    public BieuDoThongKe(){DoubleBuffered=true;BackColor=Color.White;Dock=DockStyle.Fill;MinimumSize=new(400,330);AutoScroll=true;MouseMove+=(_,e)=>goiY.SetToolTip(this,vung.FirstOrDefault(x=>x.Vung.Contains(e.Location)).Text??"");}
    public void GanDuLieu(List<DiemBieuDoDTO> data)
    {
        duLieu = !HinhTron && data.Count > 0 && data.All(x => DocKy(x.Nhan).Ngay.HasValue)
            ? data.OrderBy(x => DocKy(x.Nhan).Ngay).ToList() : data.ToList();
        AutoScrollPosition = Point.Empty; CapNhatCuon(); Invalidate();
    }
    private static (DateTime? Ngay, string HaiDong, string MoTa) DocKy(string nhan)
    {
        if (DateTime.TryParseExact(nhan, "MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var thang))
            return (thang, $"T{thang.Month:00}\n{thang.Year:0000}", "Tháng " + nhan);
        var quy = System.Text.RegularExpressions.Regex.Match(nhan, @"^Q([1-4])/(\d{4})$");
        if (quy.Success && int.Parse(quy.Groups[2].Value) is int nam && nam > 0)
            return (new DateTime(nam, (int.Parse(quy.Groups[1].Value) - 1) * 3 + 1, 1), $"Q{quy.Groups[1].Value}\n{nam:0000}", "Quý " + nhan);
        if (nhan.Length == 4 && int.TryParse(nhan, out int year) && year is > 0 and <= 9999)
            return (new DateTime(year, 1, 1), nhan, "Năm " + nhan);
        return (null, nhan, nhan);
    }
    private int LeTrai() => Math.Max(90, TextRenderer.MeasureText(duLieu.Count == 0 ? "0" : duLieu.Max(x => Math.Abs(x.GiaTri)).ToString("N0"), Font).Width + 18);
    private int RongNhom() => Math.Max((int)(52 * DeviceDpi / 96f), TextRenderer.MeasureText("2025", Font).Width + 14);
    private void CapNhatCuon()
    {
        int width = HinhTron ? 0 : LeTrai() + duLieu.Count * RongNhom() + 24;
        var size = width > ClientSize.Width ? new Size(width, 0) : Size.Empty;
        if (AutoScrollMinSize != size) AutoScrollMinSize = size;
    }
    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); if (duLieu != null) CapNhatCuon(); Invalidate(); }
    protected override void OnScroll(ScrollEventArgs e) { base.OnScroll(e); Invalidate(); }
    protected override void Dispose(bool disposing){if(disposing)goiY.Dispose();base.Dispose(disposing);}
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;vung.Clear();
        using var chu=new SolidBrush(Color.FromArgb(30,41,59));
        g.DrawString(TieuDe.Length > 0 ? TieuDe : HinhTron?"Cơ cấu tiền doanh thu PAID theo hạng vé":(TheoQuy?"Doanh thu PAID theo quý · VND":"Doanh thu PAID theo tháng · VND"),Font,chu,16,12);
        if(duLieu.Count==0 || duLieu.All(x=>x.GiaTri==0)){g.DrawString("Không có doanh thu trong bộ lọc đã tải.",Font,chu,20,65);return;}
        if(HinhTron)
        {
            float size=Math.Min(Height-90,Width*0.4f),angle=-90;var circle=new RectangleF(20,55,size,size);
            for(int i=0;i<duLieu.Count;i++)
            {
                var d=duLieu[i];float sweep=(float)(d.TyLe*3.6m);using var b=new SolidBrush(mau[i%mau.Length]);
                g.FillPie(b,circle.X,circle.Y,circle.Width,circle.Height,angle,sweep);angle+=sweep;
                var rect=new RectangleF(size+42,58+i*44,Width-size-55,42);g.FillRectangle(b,rect.X,rect.Y+3,12,12);
                string text=$"{d.Nhan}: {d.GiaTri:N0} đ ({d.TyLe:N2}%)";
                using var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.LineLimit};
                using var fontChuGiai=new Font(Font.FontFamily,9F);
                g.DrawString(d.Nhan,fontChuGiai,chu,new RectangleF(rect.X+19,rect.Y,rect.Width-19,20),fmt);
                g.DrawString($"{d.GiaTri:N0} VND · {d.TyLe:N2}%",fontChuGiai,chu,new RectangleF(rect.X+19,rect.Y+21,rect.Width-19,20),fmt);vung.Add((rect,text));
            }
            vung.Add((circle,string.Join("\n",duLieu.Select(x=>$"{x.Nhan}: {x.GiaTri:N0} đ ({x.TyLe:N2}%)"))));
        }
        else
        {
            float left=LeTrai(),top=60,labelHeight=Font.Height*2+8,footerHeight=Font.Height+12;
            float bottom=ClientSize.Height-labelHeight-footerHeight-20;
            float width=Math.Max(ClientSize.Width,AutoScrollMinSize.Width)-left-24,height=Math.Max(30,bottom-top);
            decimal min=Math.Min(0,duLieu.Min(x=>x.GiaTri)),max=Math.Max(0,duLieu.Max(x=>x.GiaTri)),range=max-min;
            float Y(decimal value)=>bottom-(float)((value-min)/range)*height;
            using var pen=new Pen(Color.LightGray);float zero=Y(0);
            for(int n=0;n<=4;n++){decimal value=min+range*n/4;float y=Y(value);g.DrawLine(pen,left,y,ClientSize.Width-16,y);g.DrawString(value.ToString("N0"),Font,chu,3,y-8);}
            float step=width/duLieu.Count;
            var clip=g.Save();g.SetClip(new RectangleF(left,top,Math.Max(1,ClientSize.Width-left-16),bottom+labelHeight+12-top));
            for(int i=0;i<duLieu.Count;i++)
            {
                var d=duLieu[i];float x=left+i*step+AutoScrollPosition.X;
                if(x+step<left || x>ClientSize.Width-16)continue;
                float y=Y(d.GiaTri);var rect=new RectangleF(x+step*.15f,Math.Min(y,zero),step*.7f,Math.Abs(zero-y));
                using var fill=new SolidBrush(d.GiaTri<0?Color.Crimson:Color.RoyalBlue);g.FillRectangle(fill,rect);
                var ky=DocKy(d.Nhan);string text=$"{ky.MoTa} — Doanh thu PAID: {d.GiaTri:N2} VND";
                vung.Add((new RectangleF(Math.Max(left,x),top,Math.Max(0,Math.Min(x+step,ClientSize.Width-16)-Math.Max(left,x)),bottom+labelHeight+12-top),text));
                bool duRong=step>=TextRenderer.MeasureText(d.Nhan,Font).Width+10;
                string label=ky.Ngay.HasValue && !duRong ? ky.HaiDong : d.Nhan;
                using var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Near,Trimming=ky.Ngay.HasValue?StringTrimming.None:StringTrimming.EllipsisCharacter};
                g.DrawString(label,Font,chu,new RectangleF(x+2,bottom+8,step-4,labelHeight),fmt);
            }
            g.Restore(clip);
            g.DrawString(NhanTruc.Length>0?NhanTruc:"Đơn vị: VND",Font,chu,left,ClientSize.Height-Font.Height-8);

        }
    }
}
