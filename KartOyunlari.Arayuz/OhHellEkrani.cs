using KartOyunlari.Ortak;
using KartOyunlari.OhHell;

namespace KartOyunlari.Arayuz;

// Oh Hell: 4 oyuncu, 0 altta, 1 sagda, 2 ustte, 3 solda (sira bu yonde gidiyor)
// her oyuncunun turu ayri secilir. alttaki "Sen" ise insan oynar, bot secilirse
// 4 bot oynar ve izleriz (Baslat ya da Tek hamle ile)
// bir oyun 4 el, her elde dagitan degisir, puanlar toplanir
public class OhHellEkrani : MasaPaneli
{
    private Random rnd = new Random();
    private OhHellOyun oyun;
    private IOhHellOyuncu[] oyuncular = new IOhHellOyuncu[4]; // insan icin null
    private string[] adlar = new string[4];
    private string[] yerler = { "alt", "sağ", "üst", "sol" };
    private int[] toplam = new int[4];
    private int elNo;
    private bool bekle; // botlar oynarken tiklamayi kapatmak icin
    private bool sozBekleniyor; // el basinda insanin sozunu bekliyoruz
    private bool otomatik; // izlerken Baslat'a basildi mi

    private ComboBox[] secimler = new ComboBox[4];
    private Button yeniOyun = new Button();
    private Button sonrakiEl = new Button();
    private Button baslat = new Button();
    private Button tekHamle = new Button();
    private NumericUpDown sozSec = new NumericUpDown();
    private Button sozVer = new Button();
    private KartKutusu[] benimKartlarim = new KartKutusu[7];
    private KartKutusu[] masaKutulari = new KartKutusu[4];
    private BilgiKutusu[] bilgiler = new BilgiKutusu[4];
    private KartKutusu kozKutusu = new KartKutusu();
    private Label durum, sozYazi;

    public OhHellEkrani()
    {
        DugmeAyarla(yeniOyun, "Yeni oyun", 15, 13);
        yeniOyun.Click += (s, e) => YeniOyun();
        DugmeAyarla(sonrakiEl, "Sonraki el", 135, 13);
        sonrakiEl.Click += (s, e) => YeniEl();
        DugmeAyarla(baslat, "Başlat", 255, 13);
        baslat.Click += (s, e) => BaslatDurdur();
        DugmeAyarla(tekHamle, "Tek hamle", 375, 13);
        tekHamle.Click += async (s, e) => { if (!bekle) await BotlarOyna(); };

        durum = YaziEkle("", 20, 570, 850, 30);
        durum.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        // soz secimi (sadece insan oynarken)
        sozYazi = YaziEkle("Sözün:", 15, 58, 60, 25);
        sozSec.SetBounds(80, 58, 50, 25);
        sozSec.Minimum = 0;
        sozSec.Maximum = OhHellOyun.KartSayisi;
        Controls.Add(sozSec);
        DugmeAyarla(sozVer, "Söz ver", 140, 55);
        sozVer.Click += async (s, e) => await SozVerildi();

        // oyuncu kutulari ve her birinin ustunde tur secimi
        Point[] kutuYeri = { new Point(20, 440), new Point(670, 250), new Point(350, 50), new Point(20, 250) };
        Point[] secimYeri = { new Point(20, 410), new Point(670, 220), new Point(560, 50), new Point(20, 220) };
        for (int i = 0; i < 4; i++)
        {
            bilgiler[i] = new BilgiKutusu { Location = kutuYeri[i], PuanYazisi = "el" };
            Controls.Add(bilgiler[i]);

            secimler[i] = SecimEkle(secimYeri[i].X, secimYeri[i].Y, i == 0); // sen + 3 MCTS
            secimler[i].SelectedIndexChanged += (s, e) => YeniOyun();
        }

        for (int i = 0; i < 7; i++)
        {
            var kutu = new KartKutusu { Location = new Point(235 + i * 88, 440), Cursor = Cursors.Hand, Kalkabilir = true };
            kutu.Click += (s, e) => KartaTiklandi(kutu);
            benimKartlarim[i] = kutu;
            Controls.Add(kutu);
        }

        // ortadaki el: her oyuncunun karti kendi tarafinda
        Point[] masaYeri = { new Point(408, 305), new Point(500, 235), new Point(408, 170), new Point(316, 235) };
        for (int i = 0; i < 4; i++)
        {
            masaKutulari[i] = new KartKutusu { Location = masaYeri[i] };
            Controls.Add(masaKutulari[i]);
        }

        YaziEkle("Koz", 730, 50, 120, 22);
        kozKutusu.Location = new Point(748, 72);
        Controls.Add(kozKutusu);
        GecmisEkle();

        YeniOyun();
    }

    private bool InsanVar => oyuncular[0] == null;

    private IOhHellOyuncu OyuncuYap(string ad)
    {
        if (ad == "Sen") return null;
        if (ad == "Rastgele") return new OhHellRastgele(rnd);
        if (ad == "Kural") return new OhHellKural();
        return new OhHellMcts(rnd);
    }

    private void YeniOyun()
    {
        if (bekle) return;

        for (int i = 0; i < 4; i++)
        {
            oyuncular[i] = OyuncuYap(secimler[i].Text);
            adlar[i] = oyuncular[i] == null ? "Sen" : oyuncular[i].Ad + " (" + yerler[i] + ")";
        }
        toplam = new int[4];
        elNo = 0;
        Otomatik(false);
        gecmis.Items.Clear();
        YeniEl();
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

    private async void YeniEl()
    {
        oyun = new OhHellOyun(rnd, elNo % 4);
        sonrakiEl.Enabled = false;
        durum.ForeColor = Color.White;
        foreach (var m in masaKutulari)
            m.Goster(null);
        GecmiseYaz("--- " + (elNo + 1) + ". el, koz: " + oyun.KozKarti + " ---");

        // soz kontrolleri sadece insan varsa gorunsun
        sozYazi.Visible = sozSec.Visible = sozVer.Visible = InsanVar;
        Kilitle(false);

        if (InsanVar)
        {
            sozBekleniyor = true;
            sozSec.Value = oyun.Soz[0];
            sozSec.Enabled = sozVer.Enabled = true;
            durum.Text = (elNo + 1) + ". el. Kurala göre sözün " + oyun.Soz[0] + ", istersen değiştirip Söz ver'e bas.";
            Ciz();
        }
        else
        {
            sozBekleniyor = false;
            durum.Text = (elNo + 1) + ". el. Başlat ya da Tek hamle ile izle.";
            SozleriYaz();
            Ciz();
            // Baslat acik kaldiysa yeni el de kendiliginden oynansin
            if (otomatik)
                await BotlarOyna();
        }
    }

    private async Task SozVerildi()
    {
        if (!sozBekleniyor) return;
        oyun.Soz[0] = (int)sozSec.Value;
        sozBekleniyor = false;
        sozSec.Enabled = sozVer.Enabled = false;
        SozleriYaz();
        Ciz();
        await BotlarOyna();
    }

    private void SozleriYaz()
    {
        for (int i = 0; i < 4; i++)
            GecmiseYaz(adlar[i] + " söz: " + oyun.Soz[i]);
    }

    private async void KartaTiklandi(KartKutusu kutu)
    {
        if (bekle || sozBekleniyor || !InsanVar || oyun.Bitti || oyun.Sira != 0 || kutu.Kart == null)
            return;

        if (!oyun.GecerliHamleler().Contains(kutu.Kart))
        {
            durum.Text = "Renge uymak zorunlu (" + KartKutusu.Sembol(oyun.Masa[0]) + ")";
            return;
        }

        Kilitle(true);
        await KartOyna(kutu.Kart);
        await BotlarOyna();
    }

    // sira insana gelene ya da el bitene kadar botlar oynar
    // izlerken: Baslat'a basildiysa el bitene kadar, basilmadiysa tek hamle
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
        Kilitle(false);

        if (oyun.Bitti)
            ElBitti();
        else if (InsanVar)
            durum.Text = "Sıra sende, bir karta tıkla.";
    }

    private async Task KartOyna(Kart kart)
    {
        int s = oyun.Sira;
        masaKutulari[s].Goster(kart);
        oyun.HamleYap(kart);
        durum.Text = adlar[s] + ": " + kart;
        GecmiseYaz(durum.Text);
        Ciz();
        await Task.Delay(500);

        // 4. kart da atildiysa el tamamlandi, kartlar biraz masada kalsin
        if (oyun.Masa.Count == 0)
        {
            durum.Text = adlar[oyun.Sira] + " eli aldı";
            GecmiseYaz(durum.Text);
            await Task.Delay(1000);
            foreach (var m in masaKutulari)
                m.Goster(null);
        }
    }

    private void ElBitti()
    {
        for (int i = 0; i < 4; i++)
            toplam[i] += oyun.Puan(i);
        Ciz();

        for (int i = 0; i < 4; i++)
            GecmiseYaz(adlar[i] + ": " + oyun.Aldigi[i] + "/" + oyun.Soz[i] + ", +" + oyun.Puan(i));

        string yazi;
        if (!InsanVar)
            yazi = "El bitti.";
        else if (oyun.Tuttu(0))
            yazi = "Sözünü tutturdun, +" + oyun.Puan(0) + " puan.";
        else
            yazi = "Tutturamadın (" + oyun.Soz[0] + " dedin, " + oyun.Aldigi[0] + " aldın).";

        elNo++;
        if (elNo < OhHellTurnuva.ElSayisi)
        {
            sonrakiEl.Enabled = true;
            durum.Text = yazi + "  Sonraki ele geç.";
            return;
        }

        // oyun bitti, en cok puani olan kazanir
        int enCok = toplam.Max();
        var kazananlar = new List<string>();
        for (int i = 0; i < 4; i++)
            if (toplam[i] == enCok)
                kazananlar.Add(adlar[i]);

        Otomatik(false);
        durum.ForeColor = Color.Gold;
        if (kazananlar.Count == 1 && kazananlar[0] == "Sen")
            durum.Text = yazi + "  Oyun bitti, kazandın!";
        else
            durum.Text = yazi + "  Oyun bitti, kazanan: " + string.Join(", ", kazananlar);
        GecmiseYaz(durum.Text);

        // birinciler arasinda sen varsa kazandin sesi
        if (InsanVar)
            SonucSesi(kazananlar.Contains("Sen") ? 0 : 1);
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
        // eli renge ve buyukluge gore sirali goster
        var el = oyun.Eller[0].OrderBy(k => k.Renk).ThenBy(k => OhHellOyun.Guc(k)).ToList();
        for (int i = 0; i < 7; i++)
            benimKartlarim[i].Goster(i < el.Count ? el[i] : null);

        for (int i = 0; i < 4; i++)
        {
            bilgiler[i].Ad = adlar[i];
            bilgiler[i].Puan = oyun.Aldigi[i];
            bilgiler[i].Alt = "Söz: " + oyun.Soz[i] + "   Toplam: " + toplam[i];
            bilgiler[i].SiraBunda = !oyun.Bitti && !sozBekleniyor && oyun.Sira == i;
            bilgiler[i].Invalidate();
        }

        kozKutusu.Goster(oyun.KozKarti);
    }
}
