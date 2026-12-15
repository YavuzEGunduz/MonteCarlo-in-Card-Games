using KartOyunlari.Ortak;
using KartOyunlari.Yirmibir;

namespace KartOyunlari.Tests;

public class YirmibirTestleri
{
    static Kart K(Renk r, int d) => new Kart(r, d);

    // listenin sonu destenin ustu, o yuzden ters cevirip veriyoruz
    // dagitim sirasi: oyuncu0, oyuncu1, oyuncu0, oyuncu1, sonra cekilenler
    static Deste SiraliDeste(params Kart[] kartlar)
    {
        var liste = kartlar.ToList();
        liste.Reverse();
        return new Deste(liste);
    }

    [Fact]
    public void BaslangictaIkiserKart()
    {
        var oyun = new YirmibirOyun(new Random(1), 0);
        Assert.Equal(2, oyun.Eller[0].Count);
        Assert.Equal(2, oyun.Eller[1].Count);
        Assert.Equal(48, oyun.Deste.Sayi);
        Assert.Equal(0, oyun.Sira);
    }

    [Fact]
    public void AsBirYaDaOnBirSayilir()
    {
        Assert.Equal(21, YirmibirOyun.Toplam(new List<Kart> { K(Renk.Kupa, 1), K(Renk.Maca, 13) }));
        Assert.Equal(13, YirmibirOyun.Toplam(new List<Kart> { K(Renk.Kupa, 1), K(Renk.Maca, 5), K(Renk.Karo, 7) }));
        Assert.Equal(12, YirmibirOyun.Toplam(new List<Kart> { K(Renk.Kupa, 1), K(Renk.Maca, 1) }));
    }

    [Fact]
    public void PatlayanKaybeder()
    {
        // oyuncu0: 10 + 6, cekince 9 gelir -> 25
        var deste = SiraliDeste(K(Renk.Kupa, 10), K(Renk.Maca, 2), K(Renk.Kupa, 6), K(Renk.Maca, 3), K(Renk.Karo, 9));
        var oyun = new YirmibirOyun(deste, 0);

        oyun.HamleYap(true);

        Assert.True(oyun.Bitti);
        Assert.Equal(1, oyun.Kazanan());
    }

    [Fact]
    public void IkisiDuruncaBuyukOlanKazanir()
    {
        // oyuncu0: 10 + 8 = 18, oyuncu1: 10 + 7 = 17
        var deste = SiraliDeste(K(Renk.Kupa, 10), K(Renk.Maca, 12), K(Renk.Kupa, 8), K(Renk.Maca, 7));
        var oyun = new YirmibirOyun(deste, 0);

        oyun.HamleYap(false);
        Assert.False(oyun.Bitti);
        Assert.Equal(1, oyun.Sira);

        oyun.HamleYap(false);
        Assert.True(oyun.Bitti);
        Assert.Equal(0, oyun.Kazanan());
    }

    [Fact]
    public void KuralOyuncu17deDurur()
    {
        var deste = SiraliDeste(K(Renk.Kupa, 10), K(Renk.Maca, 2), K(Renk.Kupa, 7), K(Renk.Maca, 3));
        var oyun = new YirmibirOyun(deste, 0);
        Assert.False(new YirmibirKural().CekilsinMi(oyun, 0));
    }

    [Fact]
    public void BelirlemeBilinenleriDegistirmez()
    {
        var oyun = new YirmibirOyun(new Random(7), 0);
        var b = YirmibirMcts.Belirle(oyun, 0, new Random(3));

        Assert.Equal(oyun.Eller[0], b.Eller[0]);
        Assert.Equal(oyun.Eller[1][1], b.Eller[1][1]);
        Assert.DoesNotContain(b.Eller[1][0], b.Eller[0]);
    }

    [Fact]
    public void Mcts20ileDurur()
    {
        //oyuncu0: 10 + Papaz = 20, cekmek neredeyse kesin patlatir
        var deste = SiraliDeste(K(Renk.Kupa, 10), K(Renk.Maca, 2), K(Renk.Kupa, 13), K(Renk.Maca, 3));
        var oyun = new YirmibirOyun(deste, 0);
        Assert.False(new YirmibirMcts(new Random(1), 2000).CekilsinMi(oyun, 0));
    }

    [Fact]
    public void CokDeste156Kart()
    {
        Assert.Equal(156, Deste.CokDeste(3).Sayi);
    }

    [Fact]
    public void KartSayanKalanKartlariBilir()
    {
        //elim 5 + 8 = 13, destede sadece 10'luklar kaldi: cekersem kesin patlarim
        var liste = new List<Kart> { K(Renk.Maca, 5), K(Renk.Karo, 9), K(Renk.Sinek, 8), K(Renk.Kupa, 8) };
        for (int i = 0; i < 12; i++)
            liste.Add(K(Renk.Kupa, 10));
        var oyun = new YirmibirOyun(SiraliDeste(liste.ToArray()), 0);

        //normal mcts bunu bilmiyor ve cekiyor, kart sayan duruyor
        Assert.True(new YirmibirMcts(new Random(1)).CekilsinMi(oyun, 0));
        Assert.False(new YirmibirMcts(new Random(1)) { KartSayar = true }.CekilsinMi(oyun, 0));
    }
}