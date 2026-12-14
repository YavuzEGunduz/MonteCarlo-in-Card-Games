using KartOyunlari.Ortak;
using KartOyunlari.Yirmibir;

namespace KartOyunlari.Arayuz;

// 21: insan (0) vs secilen rakip (1)
public class YirmibirEkrani : UserControl
{
    private Random rnd = new Random();
    private YirmibirOyun oyun;
    private IYirmibirOyuncu rakip;

    private ComboBox rakipSec = new ComboBox();
    private Button yeniOyun = new Button();
    private Button cekDugmesi = new Button();
    private Button durDugmesi = new Button();
    // eldeki kart sayisi degistigi icin kutulari her seferinde yeniden olusturuyoruz
    private List<KartKutusu> rakipKutulari = new List<KartKutusu>();
    private List<KartKutusu> benimKutularim = new List<KartKutusu>();
    private Label rakipBilgi, benimBilgi, durum;

    public YirmibirEkrani()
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

        DugmeAyarla(yeniOyun, "Yeni oyun", 215, 13);
        yeniOyun.Click += (s, e) => YeniOyun();

        DugmeAyarla(cekDugmesi, "Kart çek", 260, 270);
        cekDugmesi.Click += (s, e) => BenOyna(true);

        DugmeAyarla(durDugmesi, "Dur", 385, 270);
        durDugmesi.Click += (s, e) => BenOyna(false);

        rakipBilgi = YaziEkle("", 20, 75, 220);
        benimBilgi = YaziEkle("", 20, 415, 220);
        durum = YaziEkle("", 20, 535, 850);
        durum.Font = new Font("Segoe UI", 13, FontStyle.Bold);

        YeniOyun();
    }

    private void DugmeAyarla(Button d, string yazi, int x, int y)
    {
        d.Text = yazi;
        d.BackColor = Color.White;
        d.SetBounds(x, y, 110, 34);
        Controls.Add(d);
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
        if (rakipSec.Text == "Rastgele") rakip = new YirmibirRastgele(rnd);
        else if (rakipSec.Text == "Kural") rakip = new YirmibirKural();
        else rakip = new YirmibirMcts(rnd);

        oyun = new YirmibirOyun(rnd, rnd.Next(2));
        Ciz();

        if (oyun.Sira == 0)
            durum.Text = "Sen başlıyorsun: kart çek ya da dur.";
        else
            await RakipOyna();
    }

    // true = cek, false = dur
    private async void BenOyna(bool cek)
    {
        if (oyun.Bitti || oyun.Sira != 0)
            return;

        oyun.HamleYap(cek);
        durum.Text = cek ? "Kart çektin." : "Durdun.";
        if (oyun.Patladi(0))
            durum.Text = "21'i geçtin, patladın!";
        Ciz();

        // durduysam sira rakibe gecti
        if (!oyun.Bitti && oyun.Sira == 1)
            await RakipOyna();
    }

    // rakip durana ya da patlayana kadar oynar
    private async Task RakipOyna()
    {
        Kilitle(true);
        while (!oyun.Bitti && oyun.Sira == 1)
        {
            durum.Text = rakip.Ad + " düşünüyor...";
            // mcts dusunurken pencere donmasin diye arka planda
            bool cek = await Task.Run(() => rakip.CekilsinMi(oyun, 1));
            await Task.Delay(700);

            oyun.HamleYap(cek);
            durum.Text = rakip.Ad + (cek ? " kart çekti." : " durdu.");
            if (oyun.Patladi(1))
                durum.Text = rakip.Ad + " 21'i geçti, patladı!";
            Ciz();
        }

        if (!oyun.Bitti)
            durum.Text += "  Sıra sende.";
        Kilitle(false);
    }

    private void Kilitle(bool kilitli)
    {
        yeniOyun.Enabled = !kilitli;
        rakipSec.Enabled = !kilitli;
        cekDugmesi.Enabled = !kilitli;
        durDugmesi.Enabled = !kilitli;
    }

    private void Ciz()
    {
        // oyun bitince rakibin kapali karti da acilir
        ElCiz(rakipKutulari, oyun.Eller[1], 60, !oyun.Bitti);
        ElCiz(benimKutularim, oyun.Eller[0], 400, false);

        string rakipToplam = oyun.Bitti
            ? "Toplam: " + oyun.Toplam(1)
            : "Açık kartlar: " + YirmibirOyun.Toplam(oyun.AcikKartlar(1));
        rakipBilgi.Text = rakip.Ad + "\n" + rakipToplam + (oyun.Durdu[1] ? "\nDurdu" : "");
        benimBilgi.Text = "Sen\nToplam: " + oyun.Toplam(0) + (oyun.Durdu[0] ? "\nDurdun" : "");

        bool benimSiram = !oyun.Bitti && oyun.Sira == 0;
        cekDugmesi.Visible = benimSiram;
        durDugmesi.Visible = benimSiram;

        if (oyun.Bitti)
            durum.Text = SonucYazisi();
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
        int aralik = Math.Min(95, 560 / el.Count);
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
        if (oyun.Patladi(0)) return "Patladın, " + rakip.Ad + " kazandı" + skor;
        if (oyun.Patladi(1)) return rakip.Ad + " patladı, kazandın!" + skor;
        int k = oyun.Kazanan();
        if (k == -1) return "Oyun bitti, berabere" + skor;
        return k == 0 ? "Oyun bitti, kazandın!" + skor : "Oyun bitti, " + rakip.Ad + " kazandı" + skor;
    }
}