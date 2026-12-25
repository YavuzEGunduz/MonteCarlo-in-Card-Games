using System.Drawing.Drawing2D;
using KartOyunlari.Ortak;

namespace KartOyunlari.Arayuz;

// ekranda tek bir karti cizen kutu, resim dosyasi kullanmiyoruz
public class KartKutusu : Control
{
    private Kart kart;
    private bool kapali;
    private int asilY; // fare gelince kart kalkiyor, sonra buraya donuyor

    // true ise fare ustune gelince kart kalkar (sadece benim elim)
    public bool Kalkabilir;

    public KartKutusu()
    {
        Size = new Size(84, 119); // kart 80x115, kalani golge payi
        DoubleBuffered = true; // titremesin
        ResizeRedraw = true; // pencere buyuyunce yeniden ciz
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent; // koselerden masa gorunsun
    }

    // kart null ise bos yer cizilir
    public void Goster(Kart k, bool kapaliMi = false)
    {
        kart = k;
        kapali = kapaliMi;
        Invalidate(); // yeniden ciz
    }

    public Kart Kart => kart;

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (Kalkabilir && kart != null)
        {
            asilY = Top;
            Top = asilY - Height / 10; // pencere buyukse daha cok kalksin
        }
    }

    // pencere boyutu degistiyse eski kalkma yeri artik gecersiz
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        asilY = 0;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (Kalkabilir && asilY != 0)
            Top = asilY;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        // kart 84x119'a gore ciziliyor, kutu buyuduyse cizim de buyusun
        g.ScaleTransform(Width / 84f, Height / 119f);

        var alan = new Rectangle(1, 1, 84 - 7, 119 - 7);
        using GraphicsPath yol = YuvarlakKose(alan, 10);

        if (kart == null)
        {
            using var kesik = new Pen(Color.FromArgb(120, 255, 255, 255)) { DashStyle = DashStyle.Dash };
            g.DrawPath(kesik, yol);
            return;
        }

        // golge: ayni sekli biraz kaydirip yari saydam siyah boyuyoruz
        using (GraphicsPath golge = YuvarlakKose(new Rectangle(5, 5, alan.Width, alan.Height), 10))
        using (var golgeFirca = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
            g.FillPath(golgeFirca, golge);

        if (kapali)
        {
            g.FillPath(Brushes.DarkRed, yol);
            g.DrawPath(Pens.White, yol);
            g.DrawRectangle(Pens.White, 10, 10, alan.Width - 18, alan.Height - 18);
            return;
        }

        g.FillPath(Brushes.White, yol);
        g.DrawPath(Pens.Gray, yol);

        bool kirmizi = kart.Renk == Renk.Karo || kart.Renk == Renk.Kupa;
        Brush renk = kirmizi ? Brushes.Red : Brushes.Black;

        using var kucuk = new Font("Segoe UI", 14, FontStyle.Bold);
        using var buyuk = new Font("Segoe UI Symbol", 32);
        using var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        g.DrawString(DegerYazisi(kart), kucuk, renk, 5, 4);
        g.DrawString(Sembol(kart), buyuk, renk, new RectangleF(0, 18, alan.Width, alan.Height - 18), orta);
    }

    public static string DegerYazisi(Kart k)
    {
        switch (k.Deger)
        {
            case 1: return "A";
            case 11: return "J";
            case 12: return "Q";
            case 13: return "K";
            default: return k.Deger.ToString();
        }
    }

    public static string Sembol(Kart k)
    {
        switch (k.Renk)
        {
            case Renk.Sinek: return "♣";
            case Renk.Karo: return "♦";
            case Renk.Kupa: return "♥";
            default: return "♠";
        }
    }

    // koseleri yuvarlak dikdortgen, 4 koseye ceyrek daire koyuyoruz
    public static GraphicsPath YuvarlakKose(Rectangle r, int cap)
    {
        var yol = new GraphicsPath();
        yol.AddArc(r.Left, r.Top, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Top, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.Left, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
