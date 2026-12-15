using KartOyunlari.Ortak;

namespace KartOyunlari.Yirmibir;

public class YirmibirDugum
{
    public bool Hamle;              // true = cek, false = dur
    public int HamleYapan;
    public YirmibirDugum Ebeveyn;
    public List<YirmibirDugum> Cocuklar = new List<YirmibirDugum>();
    public List<bool> Denenmemis = new List<bool> { true, false };
    public int Ziyaret;
    public double Kazanc;

    public YirmibirDugum(bool hamle, int hamleYapan, YirmibirDugum ebeveyn)
    {
        Hamle = hamle;
        HamleYapan = hamleYapan;
        Ebeveyn = ebeveyn;
    }

    public YirmibirDugum UctSec(double c)
    {
        YirmibirDugum enIyi = null;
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

// Pistiden farki: her iterasyonda yeni bir determinizasyon yapiyoruz.
// Deste sabit kalsaydi agac siradaki karti "bilirdi" (cekersem patlar mi diye),
// bu da hile olurdu. Agacta sadece hamle sirasi (cek/dur) tutuluyor.
public class YirmibirMcts : IYirmibirOyuncu
{
    private Random rnd;
    public int Iterasyon;
    public double C = Math.Sqrt(2);
    
    //true ise onceki ellerde cikan kartlari da hesaba katar (cok desteli kutu icin)
    public bool KartSayar;

    public YirmibirMcts(Random rnd, int iterasyon = 1000)
    {
        this.rnd = rnd;
        Iterasyon = iterasyon;
    }

    public string Ad => KartSayar ? "MCTS-Sayan" : "MCTS";

    public bool CekilsinMi(YirmibirOyun oyun, int ben)
    {
        var kok = new YirmibirDugum(false, -1, null);

        for (int i = 0; i < Iterasyon; i++)
        {
            YirmibirDugum dugum = kok;
            YirmibirOyun durum = KartSayar ? SayarakBelirle(oyun, ben, rnd) : Belirle(oyun, ben, rnd);

            // 1. secim
            while (!durum.Bitti && dugum.Denenmemis.Count == 0)
            {
                dugum = dugum.UctSec(C);
                durum.HamleYap(dugum.Hamle);
            }

            // 2. genisletme
            if (!durum.Bitti)
            {
                int s = rnd.Next(dugum.Denenmemis.Count);
                bool hamle = dugum.Denenmemis[s];
                dugum.Denenmemis.RemoveAt(s);

                var yeni = new YirmibirDugum(hamle, durum.Sira, dugum);
                durum.HamleYap(hamle);
                dugum.Cocuklar.Add(yeni);
                dugum = yeni;
            }

            // 3. simulasyon (rastgele)
            while (!durum.Bitti)
                durum.HamleYap(rnd.Next(2) == 0);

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

        // en cok ziyaret edilen hamle
        YirmibirDugum enIyi = kok.Cocuklar[0];
        foreach (var c in kok.Cocuklar)
            if (c.Ziyaret > enIyi.Ziyaret)
                enIyi = c;
        return enIyi.Hamle;
    }

    // rakibin kapali karti ve destenin sirasi bilinmiyor, rastgele dagit
    public static YirmibirOyun Belirle(YirmibirOyun oyun, int ben, Random rnd)
    {
        YirmibirOyun y = oyun.Kopyala();
        int rakip = 1 - ben;

        var bilinen = new HashSet<Kart>(oyun.Eller[ben]);
        foreach (Kart k in oyun.AcikKartlar(rakip))
            bilinen.Add(k);

        var bilinmeyen = new List<Kart>();
        foreach (Kart k in Deste.TumKartlar())
            if (!bilinen.Contains(k))
                bilinmeyen.Add(k);

        Deste.Karistir(bilinmeyen, rnd);

        y.Eller[rakip][0] = bilinmeyen[0];
        y.Deste = new Deste(bilinmeyen.GetRange(1, bilinmeyen.Count - 1));
        return y;
    }

    
    //kart sayan surum: destede kalan kartlarin hangileri oldugunu biliyoruz
    //(onceki ellerde cikanlar gitti) ama sirasini bilmiyoruz, o yuzden karistiriyoruz.
    //rakibin kapali karti da bu kalanlardan biri olabilir
    public static YirmibirOyun SayarakBelirle(YirmibirOyun oyun, int ben, Random rnd)
    {
        YirmibirOyun y = oyun.Kopyala();
        int rakip = 1 - ben;

        var bilinmeyen = oyun.Deste.Kartlar();
        bilinmeyen.Add(oyun.Eller[rakip][0]);
        Deste.Karistir(bilinmeyen, rnd);

        y.Eller[rakip][0] = bilinmeyen[0];
        y.Deste = new Deste(bilinmeyen.GetRange(1, bilinmeyen.Count - 1));
        return y;
    }
}