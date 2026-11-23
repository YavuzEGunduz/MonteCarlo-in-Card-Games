using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

public class MctsDugum
{
    public Kart Hamle;              // bu dugume gelirken oynanan kart
    public int HamleYapan;          // o karti kim oynadi
    public MctsDugum Ebeveyn;
    public List<MctsDugum> Cocuklar = new List<MctsDugum>();
    public List<Kart> Denenmemis;
    public int Ziyaret;
    public double Kazanc;           // HamleYapan acisindan (galibiyet 1, beraberlik 0.5)

    public MctsDugum(Kart hamle, int hamleYapan, MctsDugum ebeveyn, List<Kart> hamleler)
    {
        Hamle = hamle;
        HamleYapan = hamleYapan;
        Ebeveyn = ebeveyn;
        Denenmemis = hamleler;
    }

    // UCT = w/n + c * sqrt(ln N / n)
    public MctsDugum UctSec(double c)
    {
        MctsDugum enIyi = null;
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

// Determinizasyonlu MCTS:
// rakibin eli, kapali masa kartlari ve deste bilinmiyor. Bunlari gorulen kartlarla
// celismeyecek sekilde rastgele dagitip (determinizasyon) tam bilgili oyun gibi UCT ile
// ariyoruz. Bunu birkac kez tekrarlayip kok hamlelerinin ziyaret sayilarini topluyoruz,
// en cok ziyaret edilen kart oynaniyor.
public class MctsOyuncu : IOyuncu
{
    private Random rnd;
    public int Iterasyon;
    public int Determinizasyon;
    public double C = Math.Sqrt(2);

    public MctsOyuncu(Random rnd, int iterasyon = 1000, int determinizasyon = 10)
    {
        this.rnd = rnd;
        Iterasyon = iterasyon;
        Determinizasyon = determinizasyon;
    }

    public string Ad => "MCTS";

    public Kart KartSec(PistiOyun oyun, int ben)
    {
        var el = oyun.Eller[ben];
        if (el.Count == 1)
            return el[0];

        var toplam = new Dictionary<Kart, int>();
        int herBirinde = Math.Max(1, Iterasyon / Determinizasyon);

        for (int d = 0; d < Determinizasyon; d++)
        {
            PistiOyun durum = Belirle(oyun, ben, rnd);
            MctsDugum kok = Ara(durum, herBirinde);

            foreach (var cocuk in kok.Cocuklar)
            {
                if (!toplam.ContainsKey(cocuk.Hamle))
                    toplam[cocuk.Hamle] = 0;
                toplam[cocuk.Hamle] += cocuk.Ziyaret;
            }
        }

        Kart enIyi = el[0];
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

    private MctsDugum Ara(PistiOyun baslangic, int iterasyon)
    {
        var kok = new MctsDugum(null, -1, null, baslangic.GecerliHamleler());

        for (int i = 0; i < iterasyon; i++)
        {
            MctsDugum dugum = kok;
            PistiOyun durum = baslangic.Kopyala();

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
                var yeni = new MctsDugum(hamle, oynayan, dugum, durum.GecerliHamleler());
                dugum.Cocuklar.Add(yeni);
                dugum = yeni;
            }

            // 3. simulasyon (rastgele oyun sonuna kadar)
            while (!durum.Bitti)
            {
                var el = durum.Eller[durum.Sira];
                durum.HamleYap(el[rnd.Next(el.Count)]);
            }

            // 4. geri yayilim
            int kazanan = durum.Kazanan();
            while (dugum != null)
            {
                dugum.Ziyaret++;
                if (kazanan == -1)
                    dugum.Kazanc += 0.5;
                else if (kazanan == dugum.HamleYapan)
                    dugum.Kazanc += 1;
                dugum = dugum.Ebeveyn;
            }
        }

        return kok;
    }

    // bilinmeyen kartlari rastgele dagitir. Benim elim ve acik kartlar ayni kalir.
    public static PistiOyun Belirle(PistiOyun oyun, int ben, Random rnd)
    {
        PistiOyun y = oyun.Kopyala();
        int rakip = 1 - ben;

        var bilinen = new HashSet<Kart>(oyun.Eller[ben]);
        foreach (Kart k in oyun.AcikKartlar)
            bilinen.Add(k);

        var bilinmeyen = new List<Kart>();
        foreach (Kart k in Deste.TumKartlar())
            if (!bilinen.Contains(k))
                bilinmeyen.Add(k);

        Deste.Karistir(bilinmeyen, rnd);

        int idx = 0;
        int rakipSayi = oyun.Eller[rakip].Count;
        y.Eller[rakip] = bilinmeyen.GetRange(idx, rakipSayi);
        idx += rakipSayi;

        for (int i = 0; i < oyun.KapaliKart; i++)
            y.Masa[i] = bilinmeyen[idx++];

        y.Deste = new Deste(bilinmeyen.GetRange(idx, bilinmeyen.Count - idx));
        return y;
    }
}
