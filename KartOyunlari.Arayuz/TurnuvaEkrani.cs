using KartOyunlari.OhHell;
using KartOyunlari.Pisti;
using KartOyunlari.Yirmibir;

namespace KartOyunlari.Arayuz;

// konsoldaki turnuvanin aynisi: 3 eslesme, sonuclar tabloda ve grafikte
// csv'ler arayuz_ on ekiyle yaziliyor, konsolun 500 oyunluk dosyalari bozulmasin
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
        oyunSec.SetBounds(70, 15, 140, 25);
        oyunSec.DropDownStyle = ComboBoxStyle.DropDownList;
        oyunSec.Items.AddRange(new object[] { "Pişti", "21", "Oh Hell 2'ye 2", "Oh Hell 1'e 3" });
        oyunSec.SelectedIndex = 0;
        Controls.Add(oyunSec);

        Controls.Add(new Label { Text = "Oyun sayısı:", Location = new Point(225, 18), AutoSize = true });
        oyunSayisi.SetBounds(310, 15, 80, 25);
        oyunSayisi.Minimum = 10;
        oyunSayisi.Maximum = 10000;
        oyunSayisi.Increment = 100;
        oyunSayisi.Value = 200;
        Controls.Add(oyunSayisi);

        calistir.Text = "Çalıştır";
        calistir.SetBounds(405, 13, 110, 30);
        calistir.Click += (s, e) => Calistir();
        Controls.Add(calistir);

        durum.SetBounds(530, 18, 345, 25);
        Controls.Add(durum);

        tablo.SetBounds(20, 55, 1130, 125);
        tablo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; // pencereyle genissin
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

        grafik.SetBounds(20, 195, 1130, 370);
        grafik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        Controls.Add(grafik);
    }

    private async void Calistir()
    {
        calistir.Enabled = false;
        tablo.Rows.Clear();
        grafik.Adlar.Clear();
        grafik.Oranlar.Clear();

        int n = (int)oyunSayisi.Value;
        string secilen = oyunSec.Text;
        bool birUc = secilen == "Oh Hell 1'e 3";
        bool ohHell = secilen.StartsWith("Oh Hell");
        string adet = ohHell ? "2 " : ""; // 2'ye 2'de her turden 2 oyuncu var

        // 1'e 3'te 4 kisi ayri ayri yarisiyor, sans %25. G1 = tek basina birinci,
        // berabere = ortak birinci, G2 = birinci olamadi
        grafik.Sans = birUc ? 25 : 50;
        tablo.Columns["G2"].HeaderText = birUc ? "Geçildi" : "G2";
        tablo.Columns["Berabere"].HeaderText = birUc ? "Ortak 1." : "Berabere";
        // oh hell 4 kisilik, tabloda kisi degil taraf var
        tablo.Columns["Oyuncu 1"].HeaderText = ohHell ? "Taraf 1" : "Oyuncu 1";
        tablo.Columns["Oyuncu 2"].HeaderText = ohHell ? "Taraf 2" : "Oyuncu 2";
        grafik.Kim = ohHell ? "Taraf 1" : "Oyuncu 1";
        grafik.Invalidate();

        var rnd = new Random(42); // konsoldaki gibi ayni tohum
        Directory.CreateDirectory("sonuclar");

        try
        {
            for (int i = 0; i < 3; i++)
            {
                durum.Text = (i + 1) + ". eşleşme oynanıyor...";

                // MCTS uzun surebilir, pencere donmasin diye arka planda
                if (birUc)
                {
                    OhHellTekSonucu t = await Task.Run(() => TekEslesme(i, n));
                    tablo.Rows.Add("1 " + t.Tek, "3 " + t.Diger, t.Birinci, t.Gecildi, t.Ortak,
                        (t.KazanmaOrani * 100).ToString("0.0"), t.Z.ToString("0.00"),
                        t.OrtPuanTek.ToString("0.0"), t.OrtPuanDiger.ToString("0.0"), "-");
                    grafik.Ekle("1 " + t.Tek + " - 3 " + t.Diger, t.KazanmaOrani);
                    continue;
                }

                TurnuvaSonucu s = await Task.Run(() => Eslesme(secilen, i, n, rnd));

                tablo.Rows.Add(adet + s.Oyuncu1, adet + s.Oyuncu2, s.Galibiyet1, s.Galibiyet2, s.Beraberlik,
                    (s.KazanmaOrani1 * 100).ToString("0.0"), s.Z.ToString("0.00"),
                    s.OrtPuan1.ToString("0.0"), s.OrtPuan2.ToString("0.0"), s.OrtHamleMs1.ToString("0.000"));
                grafik.Ekle(adet + s.Oyuncu1 + " - " + adet + s.Oyuncu2, s.KazanmaOrani1);
            }
            durum.Text = "Bitti. CSV: sonuclar/arayuz_... dosyaları";
        }
        catch (IOException)
        {
            // csv excelde aciksa yazilamiyor, program kapanmasin
            durum.Text = "CSV yazılamadı, dosya Excel'de açık olabilir.";
        }

        calistir.Enabled = true;
    }

    // konsoldaki eslesmeler: Kural-Rastgele, MCTS-Rastgele, MCTS-Kural
    private TurnuvaSonucu Eslesme(string secilen, int i, int n, Random rnd)
    {
        if (secilen == "Pişti")
        {
            IOyuncu a = i == 0 ? new KuralOyuncu() : new MctsOyuncu(rnd);
            IOyuncu b = i == 2 ? new KuralOyuncu() : new RastgeleOyuncu(rnd);
            string dosya = Path.Combine("sonuclar", "arayuz_pisti_" + a.Ad + "_" + b.Ad + ".csv");
            return Turnuva.Oynat(a, b, n, rnd, dosya);
        }
        else if (secilen == "21")
        {
            IYirmibirOyuncu a = i == 0 ? new YirmibirKural() : new YirmibirMcts(rnd);
            IYirmibirOyuncu b = i == 2 ? new YirmibirKural() : new YirmibirRastgele(rnd);
            string dosya = Path.Combine("sonuclar", "arayuz_yirmibir_" + a.Ad + "_" + b.Ad + ".csv");
            return YirmibirTurnuva.Oynat(a, b, n, rnd, dosya);
        }
        else
        {
            // oh hell 4 kisilik, masada ikiser tane oturuyorlar (OhHellTurnuva'ya bak)
            IOhHellOyuncu a = i == 0 ? new OhHellKural() : new OhHellMcts(rnd);
            IOhHellOyuncu b = i == 2 ? new OhHellKural() : new OhHellRastgele(rnd);
            string dosya = Path.Combine("sonuclar", "arayuz_ohhell_" + a.Ad + "_" + b.Ad + ".csv");
            return OhHellTurnuva.Oynat(a, b, n, rnd, dosya);
        }
    }

    // konsoldaki 9. secenegin aynisi, her eslesme ayni tohumla baslar
    private OhHellTekSonucu TekEslesme(int i, int n)
    {
        var rnd = new Random(42);
        IOhHellOyuncu tek = i == 0 ? new OhHellKural() : new OhHellMcts(rnd);
        IOhHellOyuncu diger = i == 2 ? new OhHellKural() : new OhHellRastgele(rnd);
        string dosya = Path.Combine("sonuclar", "arayuz_ohhell_1" + tek.Ad + "_3" + diger.Ad + ".csv");
        return OhHellTekTurnuva.Oynat(tek, diger, n, rnd, dosya);
    }
}

// her eslesme icin oyuncu 1'in kazanma oranini cubuk olarak cizer, sans cizgisi de var
public class CubukGrafik : Control
{
    public List<string> Adlar = new List<string>();
    public List<double> Oranlar = new List<double>();
    public int Sans = 50; // iki taraf esitse beklenen oran, 1'e 3'te 25
    public string Kim = "Oyuncu 1"; // oh hell'de "Taraf 1"

    public CubukGrafik()
    {
        DoubleBuffered = true;
        ResizeRedraw = true; // boyut degisince yeniden ciz
        BackColor = Color.White;
    }

    public void Ekle(string ad, double oran)
    {
        Adlar.Add(ad);
        Oranlar.Add(oran);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var yazi = new Font("Segoe UI", 10);
        using var baslik = new Font("Segoe UI", 11, FontStyle.Bold);

        g.DrawString(Kim + "'in kazanma oranı (%), kırmızı çizgi: şans (%" + Sans + ")", baslik, Brushes.Black, 0, 0);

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

        // sans cizgisi: bunun ustu oyuncu 1 daha iyi demek
        int sansY = alt - yukseklik * Sans / 100;
        using (var kesik = new Pen(Color.Red, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            g.DrawLine(kesik, sol, sansY, sag, sansY);

        if (Oranlar.Count == 0)
            return;

        int bolme = (sag - sol) / 3; // her zaman 3 eslesme
        int genislik = bolme / 2;
        for (int i = 0; i < Oranlar.Count; i++)
        {
            int boy = (int)(yukseklik * Oranlar[i]);
            int x = sol + i * bolme + (bolme - genislik) / 2;

            g.FillRectangle(Brushes.SteelBlue, x, alt - boy, genislik, boy);

            string oran = "%" + (Oranlar[i] * 100).ToString("0.0");
            var orta = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(oran, baslik, Brushes.Black, x + genislik / 2, alt - boy - 22, orta);
            g.DrawString(Adlar[i], yazi, Brushes.Black, x + genislik / 2, alt + 8, orta);
        }
    }
}