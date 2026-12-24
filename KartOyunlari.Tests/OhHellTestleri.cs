using KartOyunlari.Ortak;
using KartOyunlari.OhHell;

namespace KartOyunlari.Tests;

public class OhHellTestleri
{
    static Kart K(Renk r, int d) => new Kart(r, d);

    // elleri ve masayi elle ayarlamak icin. koz kupa, sira 0'da
    static OhHellOyun BosOyun()
    {
        var oyun = new OhHellOyun(new Random(3), 3);
        for (int i = 0; i < 4; i++)
            oyun.Eller[i].Clear();
        oyun.Koz = Renk.Kupa;
        oyun.Masa.Clear();
        oyun.AcikKartlar.Clear();
        oyun.Sira = 0;
        oyun.MasaBaslayan = 0;
        return oyun;
    }

    [Fact]
    public void BaslangictaYediserKart()
    {
        var oyun = new OhHellOyun(new Random(5), 0);
        for (int i = 0; i < 4; i++)
            Assert.Equal(7, oyun.Eller[i].Count);

        Assert.Equal(oyun.KozKarti.Renk, oyun.Koz);
        Assert.Equal(1, oyun.Sira); // dagitanin solundaki baslar

        var hepsi = oyun.Eller.SelectMany(e => e).ToList();
        hepsi.Add(oyun.KozKarti);
        Assert.Equal(29, hepsi.Distinct().Count());
    }

    [Fact]
    public void RengeUymakZorunlu()
    {
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 5));
        oyun.Eller[1].AddRange(new[] { K(Renk.Maca, 2), K(Renk.Kupa, 13), K(Renk.Sinek, 1) });

        oyun.HamleYap(K(Renk.Maca, 5));

        var h = oyun.GecerliHamleler();
        Assert.Single(h);
        Assert.Equal(K(Renk.Maca, 2), h[0]);
        Assert.Throws<InvalidOperationException>(() => oyun.HamleYap(K(Renk.Kupa, 13)));
    }

    [Fact]
    public void RengiYoksaHerKartOynanir()
    {
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 5));
        oyun.Eller[1].AddRange(new[] { K(Renk.Karo, 2), K(Renk.Kupa, 13), K(Renk.Sinek, 1) });

        oyun.HamleYap(K(Renk.Maca, 5));
        Assert.Equal(3, oyun.GecerliHamleler().Count);
    }

    [Fact]
    public void KozEliAlir()
    {
        // maca acildi, 2. oyuncu macasi yok diye kucuk koz (kupa 2) atti
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 10));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));
        oyun.Eller[2].Add(K(Renk.Maca, 1));
        oyun.Eller[3].Add(K(Renk.Karo, 13));

        oyun.HamleYap(K(Renk.Maca, 10));
        oyun.HamleYap(K(Renk.Kupa, 2));
        oyun.HamleYap(K(Renk.Maca, 1));
        oyun.HamleYap(K(Renk.Karo, 13));

        Assert.Equal(1, oyun.Aldigi[1]);
        Assert.Equal(1, oyun.Sira); // eli alan baslar
        Assert.True(oyun.Bitti);
    }

    [Fact]
    public void KozYoksaIlkRenginBuyuguAlir()
    {
        // karo papaz daha buyuk ama renk maca, o yuzden maca as alir
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 10));
        oyun.Eller[1].Add(K(Renk.Karo, 13));
        oyun.Eller[2].Add(K(Renk.Maca, 1));
        oyun.Eller[3].Add(K(Renk.Maca, 12));

        oyun.HamleYap(K(Renk.Maca, 10));
        oyun.HamleYap(K(Renk.Karo, 13));
        oyun.HamleYap(K(Renk.Maca, 1));
        oyun.HamleYap(K(Renk.Maca, 12));

        Assert.Equal(1, oyun.Aldigi[2]);
    }

    [Fact]
    public void SozTutarsaOnArtiSoz()
    {
        var oyun = BosOyun();
        oyun.Soz = new[] { 2, 0, 3, 1 };
        oyun.Aldigi = new[] { 2, 0, 1, 4 };

        Assert.Equal(12, oyun.Puan(0));
        Assert.Equal(10, oyun.Puan(1)); // sifir deyip hic almamak da tutturmak
        Assert.Equal(0, oyun.Puan(2));
        Assert.Equal(0, oyun.Puan(3));
    }

    [Fact]
    public void SozKurali()
    {
        // as + papaz = 2, as/papaz olmayan 3 koz -> 1 daha
        var el = new List<Kart> { K(Renk.Maca, 1), K(Renk.Karo, 13), K(Renk.Kupa, 4), K(Renk.Kupa, 9),
            K(Renk.Kupa, 11), K(Renk.Sinek, 5), K(Renk.Sinek, 7) };
        Assert.Equal(3, OhHellOyun.SozHesapla(el, Renk.Kupa));
    }

    [Fact]
    public void KuralSozuDoluncaAlmamayaCalisir()
    {
        // sozum 0, maca 10 acildi. maca 9 eli almaz, maca as alir -> maca 9
        var oyun = BosOyun();
        oyun.Soz[1] = 0;
        oyun.Eller[0].Add(K(Renk.Maca, 10));
        oyun.Eller[1].AddRange(new[] { K(Renk.Maca, 1), K(Renk.Maca, 9), K(Renk.Kupa, 3) });
        oyun.HamleYap(K(Renk.Maca, 10));

        Assert.Equal(K(Renk.Maca, 9), new OhHellKural().KartSec(oyun, 1));
    }

    [Fact]
    public void BelirlemeBilinenleriDegistirmez()
    {
        var oyun = new OhHellOyun(new Random(7), 0);
        oyun.HamleYap(oyun.GecerliHamleler()[0]);

        var b = OhHellMcts.Belirle(oyun, 2, new Random(3));

        Assert.Equal(oyun.Eller[2], b.Eller[2]);
        Assert.Equal(oyun.Masa, b.Masa);
        for (int i = 0; i < 4; i++)
            Assert.Equal(oyun.Eller[i].Count, b.Eller[i].Count);

        // baskalarina dagitilan kartlar benim elimde ya da acik kartlarda olmamali
        var hepsi = b.Eller.SelectMany(e => e).Concat(b.AcikKartlar).ToList();
        Assert.Equal(hepsi.Count, hepsi.Distinct().Count());
    }

    [Fact]
    public void MctsSozuDoluncaKucukKartAtar()
    {
        // sozum 1 ve 1 el aldim. maca 10 acildi, bende maca as ve maca 2 var.
        // as atarsam eli alip sozu bozarim, 2 atmali
        var oyun = BosOyun();
        oyun.Soz = new[] { 0, 1, 0, 0 };
        oyun.Aldigi = new[] { 0, 1, 0, 0 };
        oyun.Eller[0].Add(K(Renk.Maca, 10));
        oyun.Eller[1].AddRange(new[] { K(Renk.Maca, 1), K(Renk.Maca, 2) });
        oyun.Eller[2].AddRange(new[] { K(Renk.Karo, 4), K(Renk.Karo, 5) });
        oyun.Eller[3].AddRange(new[] { K(Renk.Sinek, 4), K(Renk.Sinek, 5) });
        oyun.Eller[0].Add(K(Renk.Karo, 6));
        oyun.HamleYap(K(Renk.Maca, 10));

        Assert.Equal(K(Renk.Maca, 2), new OhHellMcts(new Random(1), 2000).KartSec(oyun, 1));
    }

    [Fact]
    public void RengeUymayaninRengiBitmisSayilir()
    {
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 5));
        oyun.Eller[1].Add(K(Renk.Karo, 2));
        oyun.HamleYap(K(Renk.Maca, 5));
        oyun.HamleYap(K(Renk.Karo, 2));

        Assert.True(oyun.RengiYok[1, (int)Renk.Maca]);
        Assert.False(oyun.RengiYok[0, (int)Renk.Maca]);
    }

    [Fact]
    public void BelirlemeBitenRengiVermez()
    {
        // 1. oyuncu ilk elde macaya uymadi, ona hicbir dagitimda maca gelmemeli
        var oyun = new OhHellOyun(new Random(11), 0);
        oyun.Eller[1].RemoveAll(k => k.Renk == Renk.Maca);
        oyun.RengiYok[1, (int)Renk.Maca] = true;

        var rnd = new Random(4);
        for (int n = 0; n < 50; n++)
        {
            var b = OhHellMcts.Belirle(oyun, 0, rnd);
            Assert.DoesNotContain(b.Eller[1], k => k.Renk == Renk.Maca);
        }
    }

    [Fact]
    public void TekTurnuvaEsitOyuncularSansDuzeyinde()
    {
        // 4'u de ayni oyuncu olunca tek olanin orani %25 civari cikmali
        var s = OhHellTekTurnuva.Oynat(new OhHellKural(), new OhHellKural(), 2000, new Random(1), null);

        Assert.Equal(2000, s.Birinci + s.Ortak + s.Gecildi);
        Assert.InRange(s.KazanmaOrani, 0.21, 0.29);
    }
}
