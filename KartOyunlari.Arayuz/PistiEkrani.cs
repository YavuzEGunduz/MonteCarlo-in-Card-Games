using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Arayuz;

// alttaki (0) "Sen" ise insan oynar, bot secilirse iki bot oynar ve izleriz
public class PistiEkrani : MasaPaneli
{
    private Random rnd = new Random();
    private PistiOyun oyun;
    private IOyuncu[] oyuncular = new IOyuncu[2]; // insan icin null
    private string[] adlar = new string[2];
    private bool bekle; // botlar oynarken tiklamayi kapatmak icin
    private bool otomatik; // izlerken Baslat'a basildi mi

    private ComboBox[] secimler = new ComboBox[2];
    private Button yeniOyun = new Button();
    private Button baslat = new Button();
    private Button tekHamle = new Button();
    private KartKutusu[][] eller = { new KartKutusu[4], new KartKutusu[4] };
    private KartKutusu masaKutusu = new KartKutusu();
    private KartKutusu desteKutusu = new KartKutusu();
    private BilgiKutusu[] bilgiler = { new BilgiKutusu(), new BilgiKutusu() };
    private Label masaYazi, desteYazi, durum;

    public PistiEkrani()
    {
        YaziEkle("Alt:", 15, 15, 40, 25);
        secimler[0] = SecimEkle(55, 15, true);
        YaziEkle("Üst:", 160, 15, 40, 25);
        secimler[1] = SecimEkle(200, 15, false);
        foreach (var c in secimler)
            c.SelectedIndexChanged += (s, e) => YeniOyun();

        DugmeAyarla(yeniOyun, "Yeni oyun", 315, 13);
        yeniOyun.Click += (s, e) => YeniOyun();
        DugmeAyarla(baslat, "Başlat", 435, 13);
        baslat.Click += (s, e) => BaslatDurdur();
        DugmeAyarla(tekHamle, "Tek hamle", 555, 13);
        tekHamle.Click += async (s, e) => { if (!bekle) await BotlarOyna(); };

        for (int o = 0; o < 2; o++)
        {
            int y = o == 0 ? 400 : 60;
            bilgiler[o].Location = new Point(30, y);
            Controls.Add(bilgiler[o]);
            for (int i = 0; i < 4; i++)
            {
                var kutu = new KartKutusu { Location = new Point(260 + i * 95, y) };
                eller[o][i] = kutu;
                Controls.Add(kutu);
            }
        }
        foreach (var kutu in eller[0])
            kutu.Click += (s, e) => KartaTiklandi((KartKutusu)s);

        masaKutusu.Location = new Point(402, 230);
        Controls.Add(masaKutusu);
        masaYazi = YaziEkle("", 352, 352, 184, 22);

        desteKutusu.Location = new Point(650, 230);
        Controls.Add(desteKutusu);
        desteYazi = YaziEkle("", 620, 352, 144, 22);

        durum = YaziEkle("", 20, 530, 850, 40);
        durum.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        GecmisEkle();

        YeniOyun();
    }

    private bool InsanVar => oyuncular[0] == null;

    private IOyuncu OyuncuYap(string ad)
    {
        if (ad == "Sen") return null;
        if (ad == "Rastgele") return new RastgeleOyuncu(rnd);
        if (ad == "Kural") return new KuralOyuncu();
        return new MctsOyuncu(rnd);
    }

    private async void YeniOyun()
    {
        for (int i = 0; i < 2; i++)
        {
            oyuncular[i] = OyuncuYap(secimler[i].Text);
            adlar[i] = oyuncular[i] == null ? "Sen" : oyuncular[i].Ad + (i == 0 ? " (alt)" : " (üst)");
        }
        foreach (var kutu in eller[0])
        {
            kutu.Kalkabilir = InsanVar;
            kutu.Cursor = InsanVar ? Cursors.Hand : Cursors.Default;
        }

        oyun = new PistiOyun(rnd, rnd.Next(2));
        Otomatik(false);
        durum.ForeColor = Color.White;
        durum.Text = adlar[oyun.Sira] + " başlıyor.";
        if (InsanVar && oyun.Sira == 0)
            durum.Text = "Sen başlıyorsun, bir karta tıkla.";
        gecmis.Items.Clear();
        GecmiseYaz(durum.Text);
        Ciz();
        Kilitle(false);

        // insan varsa ve bot basliyorsa hemen oynasin
        if (InsanVar)
            await BotlarOyna();
    }

    private void Otomatik(bool acik)
    {
        otomatik = acik;
        baslat.Text = acik ? "Durdur" : "Başlat";
    }

    private async void BaslatDurdur()
    {
        Otomatik(!otomatik);
        // zaten oynayan bir dongu varsa o devam eder
        if (otomatik && !bekle)
            await BotlarOyna();
    }

    private async void KartaTiklandi(KartKutusu kutu)
    {
        if (bekle || !InsanVar || oyun.Bitti || oyun.Sira != 0 || kutu.Kart == null)
            return;

        Kilitle(true);
        await KartOyna(kutu.Kart);
        await BotlarOyna();
    }

    // sira insana gelene kadar botlar oynar
    // izlerken: Baslat'a basildiysa oyun bitene kadar, basilmadiysa tek hamle
    private async Task BotlarOyna()
    {
        Kilitle(true);
        while (!oyun.Bitti && oyuncular[oyun.Sira] != null)
        {
            int s = oyun.Sira;
            // mcts dusunurken pencere donmasin diye arka planda
            Kart kart = await Task.Run(() => oyuncular[s].KartSec(oyun, s));
            await KartOyna(kart);
            if (!InsanVar && !otomatik)
                break;
        }
        if (oyun.Bitti)
            Otomatik(false);
        Kilitle(false);
    }

    private async Task KartOyna(Kart kart)
    {
        int s = oyun.Sira;
        int pistiOnce = oyun.PistiSayisi[s];
        int masaOnce = oyun.Masa.Count;
        string ust = oyun.MasaUstu == null ? "boş" : oyun.MasaUstu.ToString();

        // atilan kart once masada gorunsun, sonra hamle yapilsin
        foreach (var k in eller[s])
            if (kart.Equals(k.Kart))
                k.Goster(null);
        masaKutusu.Goster(kart);
        await Task.Delay(700);

        oyun.HamleYap(kart);

        string yazi = adlar[s] + ": " + kart + "  (masa: " + ust + ")";
        durum.ForeColor = Color.White;
        if (oyun.PistiSayisi[s] > pistiOnce)
        {
            yazi += "  PİŞTİ!";
            durum.ForeColor = Color.Gold; // pisti sari yazilsin
        }
        else if (oyun.Masa.Count == 0 && masaOnce > 0)
            yazi += "  (" + (masaOnce + 1) + " kart aldı)";
        durum.Text = yazi;
        GecmiseYaz(yazi);

        if (oyun.Bitti)
        {
            durum.ForeColor = Color.Gold;
            durum.Text = SonucYazisi();
            GecmiseYaz(durum.Text);
            if (InsanVar)
                SonucSesi(oyun.Kazanan());
        }
        Ciz();
    }

    private void Kilitle(bool kilitli)
    {
        bekle = kilitli;
        yeniOyun.Enabled = !kilitli;
        foreach (var c in secimler)
            c.Enabled = !kilitli;
        // baslat/durdur oynarken de basilabilsin, tek hamle sadece beklerken
        baslat.Enabled = !InsanVar && !oyun.Bitti;
        tekHamle.Enabled = baslat.Enabled && !kilitli;
    }

    private void Ciz()
    {
        for (int o = 0; o < 2; o++)
        {
            // insan oynarken rakibin kartlari kapali, izlerken iki el de acik
            for (int i = 0; i < 4; i++)
                eller[o][i].Goster(i < oyun.Eller[o].Count ? oyun.Eller[o][i] : null, o == 1 && InsanVar);

            bilgiler[o].Ad = adlar[o];
            bilgiler[o].Puan = oyun.Puan(o);
            bilgiler[o].Alt = "Pişti: " + oyun.PistiSayisi[o] + "    Kart: " + oyun.Aldiklari[o].Count;
            bilgiler[o].SiraBunda = !oyun.Bitti && oyun.Sira == o;
            bilgiler[o].Invalidate();
        }
        masaKutusu.Goster(oyun.MasaUstu);
        masaYazi.Text = "Masada " + oyun.Masa.Count + " kart";

        // deste kapali gorunsun, hangi kart oldugu onemli degil; bitince bos yer
        desteKutusu.Goster(oyun.Deste.Sayi > 0 ? new Kart(Renk.Maca, 1) : null, true);
        desteYazi.Text = "Deste: " + oyun.Deste.Sayi;
    }

    private string SonucYazisi()
    {
        string skor = "  (" + oyun.Puan(0) + " - " + oyun.Puan(1) + ")";
        int k = oyun.Kazanan();
        if (k == -1) return "Oyun bitti, berabere" + skor;
        if (k == 0 && InsanVar) return "Oyun bitti, kazandın!" + skor;
        return "Oyun bitti, " + adlar[k] + " kazandı" + skor;
    }
}
