using System.Drawing.Drawing2D;

namespace KartOyunlari.Arayuz;

// oyun ekranlarinin ortak kismi: yesil cuha arka plan, sagda hamle gecmisi
// ve ekranlarin hepsinde kullanilan kucuk yardimcilar
public class MasaPaneli : UserControl
{
    protected ListBox gecmis = new ListBox();

    public MasaPaneli()
    {
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true; // pencere buyuyunce yeniden ciz
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var alan = new Rectangle(-Width / 4, -Height / 4, Width * 3 / 2, Height * 3 / 2);
        using var yol = new GraphicsPath();
        yol.AddEllipse(alan);
        using var firca = new PathGradientBrush(yol);
        firca.CenterColor = Color.FromArgb(40, 130, 70);
        firca.SurroundColors = new[] { Color.FromArgb(10, 60, 30) };
        e.Graphics.FillRectangle(firca, ClientRectangle);
    }

    // sag tarafa hamle listesi
    protected void GecmisEkle()
    {
        YaziEkle("Hamleler", 890, 15, 270, 22);
        gecmis.SetBounds(890, 40, 270, 540);
        gecmis.BackColor = Color.FromArgb(15, 70, 35);
        gecmis.ForeColor = Color.White;
        gecmis.BorderStyle = BorderStyle.None;
        Controls.Add(gecmis);
    }

    protected void GecmiseYaz(string satir)
    {
        gecmis.Items.Add(satir);
        gecmis.TopIndex = gecmis.Items.Count - 1; // en alta kaydir
    }

    // ortalanmis beyaz yazi
    protected Label YaziEkle(string yazi, int x, int y, int genislik, int yukseklik)
    {
        var l = new Label { Text = yazi, ForeColor = Color.White, BackColor = Color.Transparent };
        l.TextAlign = ContentAlignment.MiddleCenter;
        l.SetBounds(x, y, genislik, yukseklik);
        Controls.Add(l);
        return l;
    }

    protected void DugmeAyarla(Button d, string yazi, int x, int y, int yukseklik = 30)
    {
        d.Text = yazi;
        d.BackColor = Color.White;
        d.FlatStyle = FlatStyle.Flat;
        d.SetBounds(x, y, 110, yukseklik);
        Controls.Add(d);
    }

    // oyuncu turu secimi, senVar ise en basta "Sen" de olur
    protected ComboBox SecimEkle(int x, int y, bool senVar)
    {
        var c = new ComboBox { Location = new Point(x, y), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
        if (senVar)
            c.Items.Add("Sen");
        c.Items.AddRange(new object[] { "Rastgele", "Kural", "MCTS" });
        c.SelectedIndex = senVar ? 0 : c.Items.Count - 1; // sen ya da MCTS
        Controls.Add(c);
        return c;
    }
}
