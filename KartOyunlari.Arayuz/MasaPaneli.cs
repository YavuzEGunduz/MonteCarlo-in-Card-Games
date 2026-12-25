using System.Drawing.Drawing2D;

namespace KartOyunlari.Arayuz;

// oyun ekranlarinin ortak kismi: yesil cuha arka plan, sagda hamle gecmisi
// ve ekranlarin hepsinde kullanilan kucuk yardimcilar
public class MasaPaneli : UserControl
{
    protected ListBox gecmis = new ListBox();

    // ekranlar bu boyuta gore yerlestirildi, pencere buyuyunce hepsi orantili buyuyor
    public const int TasarimGenislik = 1170;
    public const int TasarimYukseklik = 605;
    private float olcek = 1;
    private int solBosluk, ustBosluk;
    // her kontrolun ilk konumu ve yazi boyu
    private Dictionary<Control, Rectangle> asilYer = new Dictionary<Control, Rectangle>();
    private Dictionary<Control, float> asilYazi = new Dictionary<Control, float>();

    public MasaPaneli()
    {
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true; // pencere buyuyunce yeniden ciz
    }

    // kontroller constructor'da eklendigi icin olcekleme pencere acilinca basliyor
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        HepsiniYerlestir();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (IsHandleCreated)
            HepsiniYerlestir();
    }

    // 21'de kartlar sonradan ekleniyor, onlar da olceklensin
    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (IsHandleCreated)
            Yerlestir(e.Control);
    }

    protected override void OnControlRemoved(ControlEventArgs e)
    {
        base.OnControlRemoved(e);
        asilYer.Remove(e.Control);
        asilYazi.Remove(e.Control);
    }

    private void HepsiniYerlestir()
    {
        if (Width == 0 || Height == 0)
            return;
        // en boy orani bozulmasin, kalan bosluk iki yana esit dagitilsin
        olcek = Math.Min((float)Width / TasarimGenislik, (float)Height / TasarimYukseklik);
        solBosluk = (int)((Width - TasarimGenislik * olcek) / 2);
        ustBosluk = (int)((Height - TasarimYukseklik * olcek) / 2);

        SuspendLayout();
        foreach (Control c in Controls)
            Yerlestir(c);
        ResumeLayout();
    }

    private void Yerlestir(Control c)
    {
        if (!asilYer.ContainsKey(c))
        {
            asilYer[c] = c.Bounds;
            asilYazi[c] = c.Font.Size;
        }
        Rectangle r = asilYer[c];
        c.SetBounds(solBosluk + (int)(r.X * olcek), ustBosluk + (int)(r.Y * olcek),
                    (int)(r.Width * olcek), (int)(r.Height * olcek));
        c.Font = new Font(c.Font.FontFamily, asilYazi[c] * olcek, c.Font.Style);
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

    // insan oynarken oyun bitince: 0 kazandi, 1 kaybetti, -1 berabere (ses yok)
    protected void SonucSesi(int kazanan)
    {
        if (kazanan == 0)
            Ses.Kazandi();
        else if (kazanan == 1)
            Ses.Kaybetti();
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
