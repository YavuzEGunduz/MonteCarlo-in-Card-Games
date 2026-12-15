using KartOyunlari.Pisti;
using KartOyunlari.Yirmibir;

namespace KartOyunlari.Arayuz;

// konsoldaki turnuvanin aynisi: 3 eslesme, sonuclar tabloda ve grafikte
public class TurnuvaEkrani : UserControl
{
    private ComboBox oyunSec = new ComboBox();
    private NumericUpDown oyunSayisi = new NumericUpDown();
    private Button calistir = new Button();
    private Label durum = new Label();
    private DataGridView tablo = new DataGridView();
    private CubukGrafik grafik = new CubukGrafik();

    public TurnuvaEkrani()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.White;

        Controls.Add(new Label { Text = "Oyun:", Location = new Point(20, 18), AutoSize = true });
        oyunSec.SetBounds(70, 15, 100, 25);
        oyunSec.DropDownStyle = ComboBoxStyle.DropDownList;
        oyunSec.Items.AddRange(new object[] { "Pişti", "21" });
        oyunSec.SelectedIndex = 0;
        Controls.Add(oyunSec);

        Controls.Add(new Label { Text = "Oyun sayısı:", Location = new Point(190, 18), AutoSize = true });
        oyunSayisi.SetBounds(275, 15, 80, 25);
        oyunSayisi.Minimum = 10;
        oyunSayisi.Maximum = 10000;
        oyunSayisi.Increment = 100;
        oyunSayisi.Value = 200;
        Controls.Add(oyunSayisi);

        calistir.Text = "Çalıştır";
        calistir.SetBounds(375, 13, 110, 30);
        calistir.Click += (s, e) => Calistir();
        Controls.Add(calistir);

        durum.SetBounds(500, 18, 380, 25);
        Controls.Add(durum);

        tablo.SetBounds(20, 55, 850, 125);
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.RowHeadersVisible = false;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.BackgroundColor = Color.White;
        tablo.DefaultCellStyle.SelectionBackColor = Color.White; // secili hucre mavi olmasin
        tablo.DefaultCellStyle.SelectionForeColor = Color.Black;
        // G = galibiyet, puan = ortalama puan, ms = oyuncu 1'in ortalama hamle suresi
        foreach (string baslik in new[] { "Oyuncu 1", "Oyuncu 2", "G1", "G2", "Berabere",
                                          "Kazanma %", "z", "Puan 1", "Puan 2", "Hamle ms" })
            tablo.Columns.Add(baslik, baslik);
        Controls.Add(tablo);

        grafik.SetBounds(20, 195, 850, 370);
        Controls.Add(grafik);
    }

    private async void Calistir()
    {
        calistir.Enabled = false;
        tablo.Rows.Clear();
        grafik.Sonuclar.Clear();
        grafik.Invalidate();

        int n = (int)oyunSayisi.Value;
        bool pisti = oyunSec.Text == "Pişti";
        var rnd = new Random(42); // konsoldaki gibi ayni tohum
        Directory.CreateDirectory("sonuclar");

        for (int i = 0; i < 3; i++)
        {
            durum.Text = (i + 1) + ". eşleşme oynanıyor...";

            // MCTS uzun surebilir, pencere donmasin diye arka planda
            TurnuvaSonucu s = await Task.Run(() => Eslesme(pisti, i, n, rnd));

            tablo.Rows.Add(s.Oyuncu1, s.Oyuncu2, s.Galibiyet1, s.Galibiyet2, s.Beraberlik,
                (s.KazanmaOrani1 * 100).ToString("0.0"), s.Z.ToString("0.00"),
                s.OrtPuan1.ToString("0.0"), s.OrtPuan2.ToString("0.0"), s.OrtHamleMs1.ToString("0.000"));
            grafik.Sonuclar.Add(s);
            grafik.Invalidate();
        }

        durum.Text = "Bitti. CSV dosyaları: sonuclar klasörü";
        calistir.Enabled = true;
    }

    // konsoldaki eslesmeler: Kural-Rastgele, MCTS-Rastgele, MCTS-Kural
    private TurnuvaSonucu Eslesme(bool pisti, int i, int n, Random rnd)
    {
        if (pisti)
        {
            IOyuncu a = i == 0 ? new KuralOyuncu() : new MctsOyuncu(rnd);
            IOyuncu b = i == 2 ? new KuralOyuncu() : new RastgeleOyuncu(rnd);
            string dosya = Path.Combine("sonuclar", "pisti_" + a.Ad + "_" + b.Ad + ".csv");
            return Turnuva.Oynat(a, b, n, rnd, dosya);
        }
        else
        {
            IYirmibirOyuncu a = i == 0 ? new YirmibirKural() : new YirmibirMcts(rnd);
            IYirmibirOyuncu b = i == 2 ? new YirmibirKural() : new YirmibirRastgele(rnd);
            string dosya = Path.Combine("sonuclar", "yirmibir_" + a.Ad + "_" + b.Ad + ".csv");
            return YirmibirTurnuva.Oynat(a, b, n, rnd, dosya);
        }
    }
}

// her eslesme icin oyuncu 1'in kazanma oranini cubuk olarak cizer, %50 cizgisi de var
public class CubukGrafik : Control
{
    public List<TurnuvaSonucu> Sonuclar = new List<TurnuvaSonucu>();

    public CubukGrafik()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var yazi = new Font("Segoe UI", 10);
        using var baslik = new Font("Segoe UI", 11, FontStyle.Bold);

        g.DrawString("Oyuncu 1'in kazanma oranı (%)", baslik, Brushes.Black, 0, 0);

        // cizim alani: solda eksen yazilari, altta oyuncu adlari icin bosluk
        int sol = 45, ust = 35, alt = Height - 45, sag = Width - 20;
        int yukseklik = alt - ust;

        // yatay cizgiler: 0, 25, 50, 75, 100
        for (int p = 0; p <= 100; p += 25)
        {
            int y = alt - yukseklik * p / 100;
            g.DrawLine(Pens.LightGray, sol, y, sag, y);
            g.DrawString(p.ToString(), yazi, Brushes.Gray, 5, y - 9);
        }

        // %50 cizgisi: bunun ustu oyuncu 1 daha iyi demek
        int elli = alt - yukseklik / 2;
        using (var kesik = new Pen(Color.Red, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            g.DrawLine(kesik, sol, elli, sag, elli);

        if (Sonuclar.Count == 0)
            return;

        int bolme = (sag - sol) / 3; // her zaman 3 eslesme
        int genislik = bolme / 2;
        for (int i = 0; i < Sonuclar.Count; i++)
        {
            TurnuvaSonucu s = Sonuclar[i];
            int boy = (int)(yukseklik * s.KazanmaOrani1);
            int x = sol + i * bolme + (bolme - genislik) / 2;

            g.FillRectangle(Brushes.SteelBlue, x, alt - boy, genislik, boy);

            string oran = "%" + (s.KazanmaOrani1 * 100).ToString("0.0");
            var orta = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(oran, baslik, Brushes.Black, x + genislik / 2, alt - boy - 22, orta);
            g.DrawString(s.Oyuncu1 + " - " + s.Oyuncu2, yazi, Brushes.Black, x + genislik / 2, alt + 8, orta);
        }
    }
}