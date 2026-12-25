using System.Drawing.Drawing2D;

namespace KartOyunlari.Arayuz;

// oyuncunun adi, puani ve kucuk bilgileri yari saydam bir kutuda
// sira o oyuncudaysa kenari sari olur
public class BilgiKutusu : Control
{
    public string Ad = "";
    public int Puan;
    public string Alt = ""; // alt satir, ornek: "Pişti: 1   Kart: 14"
    public string PuanYazisi = "puan"; // buyuk sayinin altindaki kucuk yazi (21de "toplam")
    public bool SiraBunda;

    public BilgiKutusu()
    {
        Size = new Size(200, 115);
        DoubleBuffered = true;
        ResizeRedraw = true; // pencere buyuyunce yeniden ciz
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // kutu 200x115'e gore ciziliyor, pencere buyuyunce o oranda buyut
        g.ScaleTransform(Width / 200f, Height / 115f);

        var alan = new Rectangle(1, 1, 200 - 3, 115 - 3);
        using GraphicsPath yol = KartKutusu.YuvarlakKose(alan, 16);
        using (var zemin = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
            g.FillPath(zemin, yol);

        Color kenarRengi = SiraBunda ? Color.Gold : Color.FromArgb(60, 255, 255, 255);
        using (var kenar = new Pen(kenarRengi, SiraBunda ? 3 : 1))
            g.DrawPath(kenar, yol);

        using var adYazi = new Font("Segoe UI Semibold", 13);
        using var puanYazi = new Font("Segoe UI", 28, FontStyle.Bold);
        using var kucukYazi = new Font("Segoe UI", 9);
        using var soluk = new SolidBrush(Color.FromArgb(200, 255, 255, 255));

        g.DrawString(Ad, adYazi, Brushes.White, 14, 10);
        g.DrawString(Puan.ToString(), puanYazi, Brushes.White, 10, 36);
        g.DrawString(PuanYazisi, kucukYazi, soluk, 14, 80);
        g.DrawString(Alt, kucukYazi, soluk, 80, 80);
    }
}
