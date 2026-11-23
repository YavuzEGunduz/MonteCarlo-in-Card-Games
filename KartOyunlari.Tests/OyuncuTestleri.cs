using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Tests;

public class OyuncuTestleri
{
    static Kart K(Renk r, int d) => new Kart(r, d);

    [Fact]
    public void KuralOyuncuEslesenKartiAtar()
    {
        var oyun = new PistiOyun(new Random(1), 0);
        oyun.Masa.Clear();
        oyun.KapaliKart = 0;
        oyun.Masa.Add(K(Renk.Kupa, 6));
        oyun.Eller[0].Clear();
        oyun.Eller[0].AddRange(new[] { K(Renk.Maca, 11), K(Renk.Karo, 6), K(Renk.Sinek, 4) });

        Assert.Equal(K(Renk.Karo, 6), new KuralOyuncu().KartSec(oyun, 0));
    }

    [Fact]
    public void KuralOyuncuPuanliKartiSaklar()
    {
        var oyun = new PistiOyun(new Random(1), 0);
        oyun.Masa.Clear();
        oyun.KapaliKart = 0;
        oyun.Masa.Add(K(Renk.Kupa, 6));
        oyun.Eller[0].Clear();
        oyun.Eller[0].AddRange(new[] { K(Renk.Karo, 10), K(Renk.Sinek, 4), K(Renk.Kupa, 1) });

        Assert.Equal(K(Renk.Sinek, 4), new KuralOyuncu().KartSec(oyun, 0));
    }

    [Fact]
    public void DeterminizasyonBilinenleriDegistirmez()
    {
        var rnd = new Random(4);
        var oyun = new PistiOyun(rnd, 0);
        // birkac hamle oynat
        for (int i = 0; i < 6; i++)
            oyun.HamleYap(oyun.Eller[oyun.Sira][0]);

        int ben = oyun.Sira;
        var b = MctsOyuncu.Belirle(oyun, ben, rnd);

        Assert.Equal(oyun.Eller[ben], b.Eller[ben]);
        Assert.Equal(oyun.Eller[1 - ben].Count, b.Eller[1 - ben].Count);
        Assert.Equal(oyun.Deste.Sayi, b.Deste.Sayi);
        Assert.Equal(oyun.Masa.Count, b.Masa.Count);
        for (int i = oyun.KapaliKart; i < oyun.Masa.Count; i++)
            Assert.Equal(oyun.Masa[i], b.Masa[i]);

        // kartlar yine 52 farkli kart olmali
        var hepsi = new List<Kart>();
        hepsi.AddRange(b.Eller[0]);
        hepsi.AddRange(b.Eller[1]);
        hepsi.AddRange(b.Masa);
        hepsi.AddRange(b.Deste.Kartlar());
        hepsi.AddRange(b.Aldiklari[0]);
        hepsi.AddRange(b.Aldiklari[1]);
        Assert.Equal(52, hepsi.Distinct().Count());
    }

    [Fact]
    public void MctsPistiFirsatiniKacirmaz()
    {
        // masada tek kart (Kupa 5), bende Sinek 5 var
        var masa = K(Renk.Kupa, 5);
        var benim = new List<Kart> { K(Renk.Sinek, 5), K(Renk.Kupa, 2), K(Renk.Maca, 3), K(Renk.Karo, 4) };
        var alinmis = new List<Kart> { K(Renk.Maca, 12), K(Renk.Karo, 13), K(Renk.Sinek, 8) };

        var kalan = Deste.TumKartlar().Where(k => !k.Equals(masa) && !benim.Contains(k) && !alinmis.Contains(k)).ToList();
        Deste.Karistir(kalan, new Random(9));

        var oyun = new PistiOyun(new Random(1), 0);
        oyun.Masa = new List<Kart> { masa };
        oyun.KapaliKart = 0;
        oyun.Eller[0] = benim;
        oyun.Eller[1] = kalan.GetRange(0, 4);
        oyun.Deste = new Deste(kalan.GetRange(4, 40));
        oyun.Aldiklari[1] = alinmis;
        oyun.SonAlan = 1;
        oyun.AcikKartlar = new List<Kart>(alinmis) { masa };

        var mcts = new MctsOyuncu(new Random(1), 2000, 10);
        Assert.Equal(K(Renk.Sinek, 5), mcts.KartSec(oyun, 0));
    }
}
