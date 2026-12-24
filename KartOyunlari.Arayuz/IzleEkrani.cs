using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Arayuz;

// iki botu pistide birbirine karsi oynatip izliyoruz, iki el de acik
public class IzleEkrani : MasaPaneli
{
    private Random rnd = new Random();
    private PistiOyun oyun;
    private IOyuncu[] oyuncular = new IOyuncu[2];
    private bool oynuyor; // otomatik oynatma acik mi
    private bool hamleYapiliyor; // ayni anda iki hamle olmasin
    private int dongu; // her baslat/durdur/yeni oyunda artar, eski dongu kendini durdursun

    private ComboBox[] secimler = { new ComboBox(), new ComboBox() };
    private Button yeniOyun = new Button();
    private Button baslatDugmesi = new Button();
    private Button adimDugmesi = new Button();
    private KartKutusu[][] eller = { new KartKutusu[4], new KartKutusu[4] };
    private KartKutusu masaKutusu = new KartKutusu();
    private BilgiKutusu[] bilgiler = { new BilgiKutusu(), new BilgiKutusu() };
    private Label masaBilgi;
    private ListBox gecmis = new ListBox();

    public IzleEkrani()
    {
        // ust satir: alt oyuncu (0) - ust oyuncu (1) secimi ve dugmeler
        YaziEkle("Alttaki:", 15, 15, 65, 30);
        YaziEkle("Üstteki:", 200, 15, 65, 30);
        for (int i = 0; i < 2; i++)
        {
            secimler[i].SetBounds(80 + i * 185, 15, 110, 25);
            secimler[i].DropDownStyle = ComboBoxStyle.DropDownList;
            secimler[i].Items.AddRange(new object[] { "Rastgele", "Kural", "MCTS" });
            Controls.Add(secimler[i]);
        }
        secimler[0].SelectedIndex = 2; // MCTS
        secimler[1].SelectedIndex = 1; // Kural

        DugmeAyarla(yeniOyun, "Yeni oyun", 410);
        yeniOyun.Click += (s, e) => YeniOyun();
        DugmeAyarla(baslatDugmesi, "Başlat", 530);
        baslatDugmesi.Click += (s, e) => BaslatDurdur();
        DugmeAyarla(adimDugmesi, "Tek hamle", 650);
        adimDugmesi.Click += async (s, e) => await HamleOyna();

        for (int o = 0; o < 2; o++)
        {
            int y = o == 0 ? 410 : 60; // alttaki 0, ustteki 1
            for (int i = 0; i < 4; i++)
            {
                eller[o][i] = new KartKutusu { Location = new Point(235 + i * 90, y) };
                Controls.Add(eller[o][i]);
            }
            bilgiler[o].Location = new Point(20, y);
            Controls.Add(bilgiler[o]);
        }

        masaKutusu.Location = new Point(370, 235);
        Controls.Add(masaKutusu);
        masaBilgi = YaziEkle("", 20, 255, 200, 50);

        YaziEkle("Hamleler", 605, 60, 270, 22);
        gecmis.SetBounds(605, 85, 270, 445);
        gecmis.BackColor = Color.FromArgb(15, 70, 35);
        gecmis.ForeColor = Color.White;
        gecmis.BorderStyle = BorderStyle.None;
        Controls.Add(gecmis);

        YeniOyun();
    }

    private void DugmeAyarla(Button d, string yazi, int x)
    {
        d.Text = yazi;
        d.BackColor = Color.White;
        d.FlatStyle = FlatStyle.Flat;
        d.SetBounds(x, 13, 110, 30);
        Controls.Add(d);
    }

    // ortalanmis beyaz yazi
    private Label YaziEkle(string yazi, int x, int y, int genislik, int yukseklik)
    {
        var l = new Label { Text = yazi, ForeColor = Color.White, BackColor = Color.Transparent };
        l.TextAlign = ContentAlignment.MiddleCenter;
        l.SetBounds(x, y, genislik, yukseklik);
        Controls.Add(l);
        return l;
    }

    private IOyuncu OyuncuYap(string ad)
    {
        if (ad == "Rastgele") return new RastgeleOyuncu(rnd);
        if (ad == "Kural") return new KuralOyuncu();
        return new MctsOyuncu(rnd);
    }

    private void YeniOyun()
    {
        oynuyor = false;
        dongu++;
        baslatDugmesi.Text = "Başlat";
        for (int i = 0; i < 2; i++)
            oyuncular[i] = OyuncuYap(secimler[i].Text);

        oyun = new PistiOyun(rnd, rnd.Next(2));
        gecmis.Items.Clear();
        gecmis.Items.Add(oyuncular[oyun.Sira].Ad + " başlıyor");
        Ciz();
    }

    private async void BaslatDurdur()
    {
        if (oynuyor)
        {
            oynuyor = false; // dongu bir sonraki hamlede durur
            dongu++;
            baslatDugmesi.Text = "Başlat";
            return;
        }

        oynuyor = true;
        dongu++;
        int benim = dongu;
        baslatDugmesi.Text = "Durdur";
        while (benim == dongu && !oyun.Bitti)
        {
            await HamleOyna();
            await Task.Delay(600); // izlenebilsin diye bekle
        }

        // arada yeni bir dongu basladiysa ona dokunma
        if (benim == dongu)
        {
            oynuyor = false;
            baslatDugmesi.Text = "Başlat";
        }
    }

    private async Task HamleOyna()
    {
        if (hamleYapiliyor || oyun.Bitti)
            return;
        hamleYapiliyor = true;
        yeniOyun.Enabled = false;
        adimDugmesi.Enabled = false;

        int s = oyun.Sira;
        // mcts dusunurken pencere donmasin diye arka planda
        Kart kart = await Task.Run(() => oyuncular[s].KartSec(oyun, s));

        int pistiOnce = oyun.PistiSayisi[s];
        int masaOnce = oyun.Masa.Count;
        string ust = oyun.MasaUstu == null ? "boş" : oyun.MasaUstu.ToString();
        oyun.HamleYap(kart);

        string satir = oyuncular[s].Ad + ": " + kart + "  (masa: " + ust + ")";
        if (oyun.PistiSayisi[s] > pistiOnce)
            satir += "  PİŞTİ!";
        else if (oyun.Masa.Count == 0 && masaOnce > 0)
            satir += "  " + (masaOnce + 1) + " kart aldı";
        gecmis.Items.Add(satir);
        gecmis.TopIndex = gecmis.Items.Count - 1; // en alta kaydir

        if (oyun.Bitti)
            gecmis.Items.Add(SonucYazisi());

        Ciz();
        hamleYapiliyor = false;
        yeniOyun.Enabled = true;
        adimDugmesi.Enabled = true;
    }

    private void Ciz()
    {
        for (int o = 0; o < 2; o++)
        {
            // izleyici iki eli de gorur
            for (int i = 0; i < 4; i++)
                eller[o][i].Goster(i < oyun.Eller[o].Count ? oyun.Eller[o][i] : null);

            bilgiler[o].Ad = oyuncular[o].Ad;
            bilgiler[o].Puan = oyun.Puan(o);
            bilgiler[o].Alt = "Pişti: " + oyun.PistiSayisi[o] + "    Kart: " + oyun.Aldiklari[o].Count;
            bilgiler[o].SiraBunda = !oyun.Bitti && oyun.Sira == o;
            bilgiler[o].Invalidate();
        }
        masaKutusu.Goster(oyun.MasaUstu);
        masaBilgi.Text = "Masada " + oyun.Masa.Count + " kart\nDestede " + oyun.Deste.Sayi + " kart";
    }

    private string SonucYazisi()
    {
        string skor = " (" + oyun.Puan(0) + " - " + oyun.Puan(1) + ")";
        int k = oyun.Kazanan();
        if (k == -1) return "Oyun bitti, berabere" + skor;
        return "Oyun bitti, " + oyuncular[k].Ad + " kazandı" + skor;
    }
}
