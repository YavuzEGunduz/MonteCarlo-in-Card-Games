using KartOyunlari.Ortak;

namespace KartOyunlari.OhHell;

public class OhHellDugum
{
    public Kart Hamle;
    public int HamleYapan;
    public OhHellDugum Ebeveyn;
    public List<OhHellDugum> Cocuklar = new List<OhHellDugum>();
    public List<Kart> Denenmemis;
    public int Ziyaret;
    public double Kazanc;           // HamleYapan sozunu tutturduysa 1

    public OhHellDugum(Kart hamle, int hamleYapan, OhHellDugum ebeveyn, List<Kart> hamleler)
    {
        Hamle = hamle;
        HamleYapan = hamleYapan;
        Ebeveyn = ebeveyn;
        Denenmemis = hamleler;
    }

    public OhHellDugum UctSec(double c)
    {
        OhHellDugum enIyi = null;
        double enIyiDeger = double.MinValue;
        foreach (var d in Cocuklar)
        {
            double uct = d.Kazanc / d.Ziyaret + c * Math.Sqrt(Math.Log(Ziyaret) / d.Ziyaret);
            if (uct > enIyiDeger)
            {
                enIyiDeger = uct;
                enIyi = d;
            }
        }
        return enIyi;
    }
}

// Pistideki MCTS'in aynisi, farklari:
// - 4 oyuncu var, her dugum kendi oyuncusu acisindan degerlendiriliyor
//   (o oyuncu sozunu tutturdu mu, kazanma degil)
// - arama elin sonuna kadar gidiyor, sozler belli oldugu icin bu yetiyor
// - simulasyonda da renge uyma kurali var (GecerliHamleler)
public class OhHellMcts : IOhHellOyuncu
{
    private Random rnd;
    public int Iterasyon;
    public int Determinizasyon;
    public double C = Math.Sqrt(2);

    public OhHellMcts(Random rnd, int iterasyon = 1000, int determinizasyon = 10)
    {
        this.rnd = rnd;
        Iterasyon = iterasyon;
        Determinizasyon = determinizasyon;
    }

    public string Ad => "MCTS";

    public Kart KartSec(OhHellOyun oyun, int ben)
    {
        var hamleler = oyun.GecerliHamleler();
        if (hamleler.Count == 1)
            return hamleler[0];

        var toplam = new Dictionary<Kart, int>();
        int herBirinde = Math.Max(1, Iterasyon / Determinizasyon);

        for (int d = 0; d < Determinizasyon; d++)
        {
            OhHellOyun durum = Belirle(oyun, ben, rnd);
            OhHellDugum kok = Ara(durum, herBirinde);

            foreach (var cocuk in kok.Cocuklar)
            {
                if (!toplam.ContainsKey(cocuk.Hamle))
                    toplam[cocuk.Hamle] = 0;
                toplam[cocuk.Hamle] += cocuk.Ziyaret;
            }
        }

        Kart enIyi = hamleler[0];
        int enCok = -1;
        foreach (var x in toplam)
        {
            if (x.Value > enCok)
            {
                enCok = x.Value;
                enIyi = x.Key;
            }
        }
        return enIyi;
    }

    private OhHellDugum Ara(OhHellOyun baslangic, int iterasyon)
    {
        var kok = new OhHellDugum(null, -1, null, baslangic.GecerliHamleler());

        for (int i = 0; i < iterasyon; i++)
        {
            OhHellDugum dugum = kok;
            OhHellOyun durum = baslangic.Kopyala();

            // 1. secim
            while (dugum.Denenmemis.Count == 0 && dugum.Cocuklar.Count > 0)
            {
                dugum = dugum.UctSec(C);
                durum.HamleYap(dugum.Hamle);
            }

            // 2. genisletme
            if (dugum.Denenmemis.Count > 0)
            {
                int s = rnd.Next(dugum.Denenmemis.Count);
                Kart hamle = dugum.Denenmemis[s];
                dugum.Denenmemis.RemoveAt(s);

                int oynayan = durum.Sira;
                durum.HamleYap(hamle);
                var yeni = new OhHellDugum(hamle, oynayan, dugum, durum.GecerliHamleler());
                dugum.Cocuklar.Add(yeni);
                dugum = yeni;
            }

            // 3. simulasyon (rastgele ama kurala uygun)
            while (!durum.Bitti)
            {
                var h = durum.GecerliHamleler();
                durum.HamleYap(h[rnd.Next(h.Count)]);
            }

            // 4. geri yayilim
            while (dugum != null)
            {
                dugum.Ziyaret++;
                if (dugum.HamleYapan != -1 && durum.Tuttu(dugum.HamleYapan))
                    dugum.Kazanc += 1;
                dugum = dugum.Ebeveyn;
            }
        }

        return kok;
    }

    // baskalarinin elleri bilinmiyor, gorulmeyen kartlari rastgele dagitiyoruz
    // (benim elim, acik koz karti ve oynanan kartlar ayni kalir)
    // renge uymamis oyuncuya o renkten kart verilmiyor (RengiYok)
    public static OhHellOyun Belirle(OhHellOyun oyun, int ben, Random rnd)
    {
        OhHellOyun y = oyun.Kopyala();

        var bilinen = new HashSet<Kart>(oyun.Eller[ben]);
        foreach (Kart k in oyun.AcikKartlar)
            bilinen.Add(k);

        var bilinmeyen = new List<Kart>();
        foreach (Kart k in Deste.TumKartlar())
            if (!bilinen.Contains(k))
                bilinmeyen.Add(k);

        // karistirip sirayla dagitmayi deniyoruz, biri elini dolduramazsa bastan.
        // cok nadiren hic tutmazsa kisitsiz dagitiyoruz (eski hali)
        for (int deneme = 0; deneme < 50; deneme++)
        {
            Deste.Karistir(bilinmeyen, rnd);
            if (KisitliDagit(oyun, y, ben, bilinmeyen))
                return y;
        }

        Deste.Karistir(bilinmeyen, rnd);
        int idx = 0;
        for (int i = 0; i < 4; i++)
        {
            if (i == ben) continue;
            int sayi = oyun.Eller[i].Count;
            y.Eller[i] = bilinmeyen.GetRange(idx, sayi);
            idx += sayi;
        }
        return y;
    }

    private static bool KisitliDagit(OhHellOyun oyun, OhHellOyun y, int ben, List<Kart> kartlar)
    {
        var kalan = new List<Kart>(kartlar);
        for (int i = 0; i < 4; i++)
        {
            if (i == ben) continue;
            var el = new List<Kart>();
            foreach (Kart k in kalan)
            {
                if (el.Count == oyun.Eller[i].Count) break;
                if (!oyun.RengiYok[i, (int)k.Renk])
                    el.Add(k);
            }
            if (el.Count < oyun.Eller[i].Count)
                return false;

            foreach (Kart k in el)
                kalan.Remove(k);
            y.Eller[i] = el;
        }
        return true;
    }
}
