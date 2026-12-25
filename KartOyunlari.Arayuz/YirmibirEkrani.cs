using KartOyunlari.Ortak;
using KartOyunlari.Yirmibir;

namespace KartOyunlari.Arayuz;

// 21: alttaki (0) "Sen" ise insan oynar, bot secilirse iki bot oynar ve izleriz
public class YirmibirEkrani : MasaPaneli
{
    private Random rnd = new Random();
    private YirmibirOyun oyun;
    private IYirmibirOyuncu[] oyuncular = new IYirmibirOyuncu[2]; // insan icin null
    private string[] adlar = new string[2];
    private bool bekle; // botlar oynarken
    private bool otomatik; // izlerken Baslat'a basildi mi

    private ComboBox[] secimler = new ComboBox[2];
    private Button yeniOyun = new Button();
    private Button baslat = new Button();
    private Button tekHamle = new Button();
    private Button cekDugmesi = new Button();
    private Button durDugmesi = new Button();
    // eldeki kart sayisi degistigi icin kutulari her seferinde yeniden olusturuyoruz
    private List<KartKutusu>[] elKutulari = { new List<KartKutusu>(), new List<KartKutusu>() };
    private KartKutusu desteKutusu = new KartKutusu();
    private BilgiKutusu[] bilgiler = { new BilgiKutusu(), new BilgiKutusu() };
    private Label desteYazi, durum;

    public YirmibirEkrani()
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

        DugmeAyarla(cekDugmesi, "Kart çek", 300, 262, 40);
        cekDugmesi.Click += (s, e) => BenOyna(true);
        DugmeAyarla(durDugmesi, "Dur", 430, 262, 40);
        durDugmesi.Click += (s, e) => BenOyna(false);

        bilgiler[0].Location = new Point(30, 400);
        bilgiler[1].Location = new Point(30, 60);
        foreach (var b in bilgiler)
        {
            b.PuanYazisi = "toplam";
            Controls.Add(b);
        }

        desteKutusu.Location = new Point(760, 230);
        Controls.Add(desteKutusu);
        desteYazi = YaziEkle("", 730, 352, 144, 22);

        durum = YaziEkle("", 20, 530, 850, 40);
        durum.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        GecmisEkle();

        YeniOyun();
    }

    private bool InsanVar => oyuncular[0] == null;

    private IYirmibirOyuncu OyuncuYap(string ad)
    {
        if (ad == "Sen") return null;
        if (ad == "Rastgele") return new YirmibirRastgele(rnd);
        if (ad == "Kural") return new YirmibirKural();
        return new YirmibirMcts(rnd);
    }

    private async void YeniOyun()
    {
        for (int i = 0; i < 2; i++)
        {
            oyuncular[i] = OyuncuYap(secimler[i].Text);
            adlar[i] = oyuncular[i] == null ? "Sen" : oyuncular[i].Ad + (i == 0 ? " (alt)" : " (üst)");
        }

        oyun = new YirmibirOyun(rnd, rnd.Next(2));
        Otomatik(false);
        durum.ForeColor = Color.White;
        durum.Text = adlar[oyun.Sira] + " başlıyor.";
        if (InsanVar && oyun.Sira == 0)
            durum.Text = "Sen başlıyorsun: kart çek ya da dur.";
        gecmis.Items.Clear();
        GecmiseYaz(adlar[oyun.Sira] + " başlıyor");
        Ciz();
        Kilitle(false);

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

    // true = cek, false = dur
    private async void BenOyna(bool cek)
    {
        if (bekle || !InsanVar || oyun.Bitti || oyun.Sira != 0)
            return;

        HamleYap(cek);
        // durduysam sira rakibe gecti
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
            durum.Text = adlar[s] + " düşünüyor...";
            // mcts dusunurken pencere donmasin diye arka planda
            bool cek = await Task.Run(() => oyuncular[s].CekilsinMi(oyun, s));
            await Task.Delay(700);
            HamleYap(cek);
            if (!InsanVar && !otomatik)
                break;
        }
        if (oyun.Bitti)
            Otomatik(false);
        else if (InsanVar)
            durum.Text += "  Sıra sende.";
        Kilitle(false);
    }

    private void HamleYap(bool cek)
    {
        int s = oyun.Sira;
        oyun.HamleYap(cek);
        string yazi = adlar[s] + (cek ? " kart çekti: " + oyun.Eller[s].Last() : " durdu.");
        if (oyun.Patladi(s))
            yazi += "  21'i geçti, patladı!";
        durum.Text = yazi;
        GecmiseYaz(yazi);
        Ciz();
        if (oyun.Bitti)
        {
            GecmiseYaz(durum.Text);
            if (InsanVar)
                SonucSesi(oyun.Kazanan());
        }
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
        cekDugmesi.Enabled = durDugmesi.Enabled = !kilitli;
    }

    private void Ciz()
    {
        for (int o = 0; o < 2; o++)
        {
            // insan oynarken rakibin ilk karti kapali, oyun bitince ya da izlerken acik
            bool gizli = o == 1 && InsanVar && !oyun.Bitti;
            ElCiz(elKutulari[o], oyun.Eller[o], o == 0 ? 400 : 60, gizli);

            // kapali karti bilmiyoruz, sadece acik kartlarin toplamini gosteriyoruz
            bilgiler[o].Ad = adlar[o];
            bilgiler[o].Puan = gizli ? YirmibirOyun.Toplam(oyun.AcikKartlar(o)) : oyun.Toplam(o);
            bilgiler[o].PuanYazisi = gizli ? "açık kartlar" : "toplam";
            bilgiler[o].Alt = oyun.Durdu[o] ? "Durdu" : "";
            bilgiler[o].SiraBunda = !oyun.Bitti && oyun.Sira == o;
            bilgiler[o].Invalidate();
        }

        // deste kapali gorunsun, hangi kart oldugu onemli degil
        desteKutusu.Goster(new Kart(Renk.Maca, 1), true);
        desteYazi.Text = "Deste: " + oyun.Deste.Sayi;

        bool benimSiram = InsanVar && !oyun.Bitti && oyun.Sira == 0;
        cekDugmesi.Visible = benimSiram;
        durDugmesi.Visible = benimSiram;

        if (oyun.Bitti)
        {
            durum.ForeColor = Color.Gold;
            durum.Text = SonucYazisi();
        }
    }

    // eski kutulari silip eldeki her kart icin yenisini koyar
    private void ElCiz(List<KartKutusu> kutular, List<Kart> el, int y, bool ilkKapali)
    {
        foreach (var k in kutular)
        {
            Controls.Remove(k);
            k.Dispose();
        }
        kutular.Clear();

        // kart cok olursa ust uste binsin, ekrandan tasmasin
        int aralik = Math.Min(95, 440 / el.Count);
        for (int i = 0; i < el.Count; i++)
        {
            var kutu = new KartKutusu { Location = new Point(260 + i * aralik, y) };
            kutu.Goster(el[i], ilkKapali && i == 0);
            kutular.Add(kutu);
            Controls.Add(kutu);
            kutu.BringToFront();
        }
    }

    private string SonucYazisi()
    {
        string skor = "  (" + oyun.Toplam(0) + " - " + oyun.Toplam(1) + ")";
        int k = oyun.Kazanan();
        if (k == -1) return "Oyun bitti, berabere" + skor;
        if (k == 0 && InsanVar) return "Oyun bitti, kazandın!" + skor;
        return "Oyun bitti, " + adlar[k] + " kazandı" + skor;
    }
}
