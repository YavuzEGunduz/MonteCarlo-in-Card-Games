using KartOyunlari.Ortak;

namespace KartOyunlari.Tests;

public class KartDesteTestleri
{
    [Fact]
    public void KartYaziyaCevrilir()
    {
        Assert.Equal("Karo 10", new Kart(Renk.Karo, 10).ToString());
        Assert.Equal("Sinek As", new Kart(Renk.Sinek, 1).ToString());
        Assert.Equal("Maça Vale", new Kart(Renk.Maca, 11).ToString());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(14)]
    public void GecersizDegerHataVerir(int deger)
    {
        Assert.Throws<ArgumentException>(() => new Kart(Renk.Kupa, deger));
    }

    [Fact]
    public void AyniKartlarEsittir()
    {
        Assert.Equal(new Kart(Renk.Kupa, 5), new Kart(Renk.Kupa, 5));
        Assert.NotEqual(new Kart(Renk.Kupa, 5), new Kart(Renk.Maca, 5));
    }

    [Fact]
    public void Deste52FarkliKart()
    {
        var d = new Deste();
        Assert.Equal(52, d.Sayi);
        Assert.Equal(52, d.Kartlar().Distinct().Count());
    }

    [Fact]
    public void KaristirmaKartKaybettirmez()
    {
        var d = new Deste();
        d.Karistir(new Random(1));
        var kartlar = d.Kartlar();

        Assert.Equal(52, kartlar.Distinct().Count());
        // sira degismis olmali
        Assert.NotEqual(Deste.TumKartlar(), kartlar);
    }

    [Fact]
    public void CekUsttekiKartiVerir()
    {
        var d = new Deste(new List<Kart> { new Kart(Renk.Sinek, 2), new Kart(Renk.Karo, 7) });
        Assert.Equal(new Kart(Renk.Karo, 7), d.Cek());
        Assert.Equal(1, d.Sayi);
        d.Cek();
        Assert.Throws<InvalidOperationException>(() => d.Cek());
    }

    [Fact]
    public void KaristirmaDagilimiKabacaEsit()
    {
        // ilk kartin her konuma dusme sayisi birbirine yakin olmali
        var rnd = new Random(7);
        int[] sayac = new int[5];
        for (int i = 0; i < 50000; i++)
        {
            var liste = new List<Kart>();
            for (int j = 1; j <= 5; j++) liste.Add(new Kart(Renk.Kupa, j));
            Deste.Karistir(liste, rnd);
            sayac[liste.FindIndex(k => k.Deger == 1)]++;
        }
        foreach (int s in sayac)
            Assert.InRange(s, 9500, 10500);
    }
}
