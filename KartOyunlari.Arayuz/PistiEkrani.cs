using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Arayuz;

// insan (0) vs secilen rakip (1)
public class PistiEkrani : UserControl
{
    private Random rnd = new Random();
    private PistiOyun oyun;
    private IOyuncu rakip;
    private bool bekle; // rakip oynarken tiklamayi kapatmak icin

    private ComboBox rakipSec = new ComboBox();
    private Button yeniOyun = new Button();
    private KartKutusu[] rakipKartlari = new KartKutusu[4];
    private KartKutusu[] benimKartlarim = new KartKutusu[4];
    private KartKutusu masaKutusu = new KartKutusu();
    private Label rakipBilgi, benimBilgi, masaBilgi, durum;

    public PistiEkrani()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.DarkGreen;

        YaziEkle("Rakip:", 20, 18, 60);
        rakipSec.Location = new Point(80, 15);
        rakipSec.Width = 120;
        rakipSec.DropDownStyle = ComboBoxStyle.DropDownList;
        rakipSec.Items.AddRange(new object[] { "Rastgele", "Kural", "MCTS" });
        rakipSec.SelectedIndex = 2;
        rakipSec.SelectedIndexChanged += (s, e) => YeniOyun();
        Controls.Add(rakipSec);

        yeniOyun.Text = "Yeni oyun";
        yeniOyun.BackColor = Color.White;
        yeniOyun.SetBounds(215, 13, 110, 30);
        yeniOyun.Click += (s, e) => YeniOyun();
        Controls.Add(yeniOyun);

        for (int i = 0; i < 4; i++)
        {
            rakipKartlari[i] = new KartKutusu { Location = new Point(260 + i * 95, 60) };
            Controls.Add(rakipKartlari[i]);

            var kutu = new KartKutusu { Location = new Point(260 + i * 95, 400), Cursor = Cursors.Hand };
            kutu.Click += (s, e) => KartaTiklandi(kutu);
            benimKartlarim[i] = kutu;
            Controls.Add(kutu);
        }

        masaKutusu.Location = new Point(402, 230);
        Controls.Add(masaKutusu);

        rakipBilgi = YaziEkle("", 20, 75, 220);
        masaBilgi = YaziEkle("", 20, 260, 220);
        benimBilgi = YaziEkle("", 20, 415, 220);
        durum = YaziEkle("", 20, 535, 850);
        durum.Font = new Font("Segoe UI", 13, FontStyle.Bold);

        YeniOyun();
    }

    private Label YaziEkle(string yazi, int x, int y, int genislik)
    {
        var l = new Label { Text = yazi, ForeColor = Color.White };
        l.SetBounds(x, y, genislik, 85);
        Controls.Add(l);
        return l;
    }

    private async void YeniOyun()
    {
        if (rakipSec.Text == "Rastgele") rakip = new RastgeleOyuncu(rnd);
        else if (rakipSec.Text == "Kural") rakip = new KuralOyuncu();
        else rakip = new MctsOyuncu(rnd);

        oyun = new PistiOyun(rnd, rnd.Next(2));
        Ciz();

        if (oyun.Sira == 0)
            durum.Text = "Sen başlıyorsun, bir karta tıkla.";
        else
        {
            durum.Text = rakip.Ad + " başlıyor...";
            await RakipOyna();
        }
    }

    private async void KartaTiklandi(KartKutusu kutu)
    {
        if (bekle || oyun.Bitti || oyun.Sira != 0 || kutu.Kart == null)
            return;

        await KartOyna(kutu.Kart);
        if (!oyun.Bitti)
            await RakipOyna();
    }

    private async Task RakipOyna()
    {
        Kilitle(true);
        // mcts dusunurken pencere donmasin diye arka planda
        Kart kart = await Task.Run(() => rakip.KartSec(oyun, 1));
        await KartOyna(kart);
    }

    private async Task KartOyna(Kart kart)
    {
        Kilitle(true);
        int s = oyun.Sira;
        int pistiOnce = oyun.PistiSayisi[s];
        int masaOnce = oyun.Masa.Count;

        // atilan kart once masada gorunsun, sonra hamle yapilsin
        KartKutusu[] el = s == 0 ? benimKartlarim : rakipKartlari;
        foreach (var k in el)
            if (kart.Equals(k.Kart))
                k.Goster(null);
        masaKutusu.Goster(kart);
        await Task.Delay(700);

        oyun.HamleYap(kart);

        string yazi = (s == 0 ? "Sen attın: " : rakip.Ad + " attı: ") + kart;
        if (oyun.PistiSayisi[s] > pistiOnce)
            yazi += "  PİŞTİ!";
        else if (oyun.Masa.Count == 0 && masaOnce > 0)
            yazi += "  (" + (masaOnce + 1) + " kart aldı)";
        durum.Text = yazi;

        if (oyun.Bitti)
            durum.Text = SonucYazisi();

        Ciz();
        Kilitle(false);
    }

    private void Kilitle(bool kilitli)
    {
        bekle = kilitli;
        yeniOyun.Enabled = !kilitli;
        rakipSec.Enabled = !kilitli;
    }

    private void Ciz()
    {
        for (int i = 0; i < 4; i++)
        {
            // rakibin kartlari kapali gosterilir
            rakipKartlari[i].Goster(i < oyun.Eller[1].Count ? oyun.Eller[1][i] : null, true);
            benimKartlarim[i].Goster(i < oyun.Eller[0].Count ? oyun.Eller[0][i] : null);
        }
        masaKutusu.Goster(oyun.MasaUstu);

        rakipBilgi.Text = rakip.Ad + "\n" + Bilgi(1);
        benimBilgi.Text = "Sen\n" + Bilgi(0);
        masaBilgi.Text = "Masada " + oyun.Masa.Count + " kart\nDestede " + oyun.Deste.Sayi + " kart";
    }

    private string Bilgi(int o)
    {
        return "Puan: " + oyun.Puan(o) + "\nPişti: " + oyun.PistiSayisi[o] + "\nAldığı kart: " + oyun.Aldiklari[o].Count;
    }

    private string SonucYazisi()
    {
        string skor = "  (" + oyun.Puan(0) + " - " + oyun.Puan(1) + ")";
        int k = oyun.Kazanan();
        if (k == -1) return "Oyun bitti, berabere" + skor;
        return k == 0 ? "Oyun bitti, kazandın!" + skor : "Oyun bitti, " + rakip.Ad + " kazandı" + skor;
    }
}