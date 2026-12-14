using System.Drawing.Drawing2D;
using KartOyunlari.Ortak;

namespace KartOyunlari.Arayuz;

// ekranda tek bir karti cizen kutu, resim dosyasi kullanmiyoruz
public class KartKutusu : Control
{
    private Kart kart;
    private bool kapali;

    public KartKutusu()
    {
        Size = new Size(80, 115);
        DoubleBuffered = true; // titremesin
    }

    // kart null ise bos yer cizilir
    public void Goster(Kart k, bool kapaliMi = false)
    {
        kart = k;
        kapali = kapaliMi;
        Invalidate(); // yeniden ciz
    }

    public Kart Kart => kart;

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var alan = new Rectangle(1, 1, Width - 3, Height - 3);
        using GraphicsPath yol = YuvarlakKose(alan, 10);

        if (kart == null)
        {
            using var kesik = new Pen(Color.FromArgb(120, 255, 255, 255)) { DashStyle = DashStyle.Dash };
            g.DrawPath(kesik, yol);
            return;
        }

        if (kapali)
        {
            g.FillPath(Brushes.DarkRed, yol);
            g.DrawPath(Pens.White, yol);
            g.DrawRectangle(Pens.White, 10, 10, Width - 21, Height - 21);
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
        g.DrawString(Sembol(kart), buyuk, renk, new RectangleF(0, 18, Width, Height - 18), orta);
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
    private static GraphicsPath YuvarlakKose(Rectangle r, int cap)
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