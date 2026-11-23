using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Tests;

public class PistiTestleri
{
    static Kart K(Renk r, int d) => new Kart(r, d);

    // masayi ve elleri elle ayarlamak icin bos bir oyun
    static PistiOyun BosOyun()
    {
        var oyun = new PistiOyun(new Random(3), 0);
        oyun.Masa.Clear();
        oyun.KapaliKart = 0;
        oyun.Eller[0].Clear();
        oyun.Eller[1].Clear();
        oyun.AcikKartlar.Clear();
        return oyun;
    }

    [Fact]
    public void BaslangictaDagitimDogru()
    {
        var oyun = new PistiOyun(new Random(5), 0);
        Assert.Equal(4, oyun.Masa.Count);
        Assert.Equal(3, oyun.KapaliKart);
        Assert.Equal(4, oyun.Eller[0].Count);
        Assert.Equal(4, oyun.Eller[1].Count);
        Assert.Equal(40, oyun.Deste.Sayi);
    }

    [Fact]
    public void AyniDegerYiginiAlir()
    {
        var oyun = BosOyun();
        oyun.Masa.AddRange(new[] { K(Renk.Kupa, 3), K(Renk.Maca, 8) });
        oyun.Eller[0].Add(K(Renk.Karo, 8));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Karo, 8));

        Assert.Empty(oyun.Masa);
        Assert.Equal(3, oyun.Aldiklari[0].Count);
        Assert.Equal(0, oyun.PistiSayisi[0]);
        Assert.Equal(1, oyun.Sira);
    }

    [Fact]
    public void FarkliDegerMasayaEklenir()
    {
        var oyun = BosOyun();
        oyun.Masa.Add(K(Renk.Kupa, 3));
        oyun.Eller[0].Add(K(Renk.Karo, 9));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Karo, 9));

        Assert.Equal(2, oyun.Masa.Count);
        Assert.Equal(K(Renk.Karo, 9), oyun.MasaUstu);
    }

    [Fact]
    public void TekKartiAlmakPisti()
    {
        var oyun = BosOyun();
        oyun.Masa.Add(K(Renk.Kupa, 5));
        oyun.Eller[0].Add(K(Renk.Sinek, 5));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Sinek, 5));

        Assert.Equal(1, oyun.PistiSayisi[0]);
        Assert.Equal(10, oyun.PistiPuani[0]);
    }

    [Fact]
    public void ValeIleValePisti20Puan()
    {
        var oyun = BosOyun();
        oyun.Masa.Add(K(Renk.Kupa, 11));
        oyun.Eller[0].Add(K(Renk.Maca, 11));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Maca, 11));

        Assert.Equal(20, oyun.PistiPuani[0]);
    }

    [Fact]
    public void ValeHerSeyiAlirAmaPistiSayilmaz()
    {
        var oyun = BosOyun();
        oyun.Masa.Add(K(Renk.Kupa, 7));
        oyun.Eller[0].Add(K(Renk.Maca, 11));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Maca, 11));

        Assert.Empty(oyun.Masa);
        Assert.Equal(2, oyun.Aldiklari[0].Count);
        Assert.Equal(0, oyun.PistiPuani[0]);
    }

    [Fact]
    public void BosMasayaValeAtilinca()
    {
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 11));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Maca, 11));

        Assert.Single(oyun.Masa);
        Assert.Empty(oyun.Aldiklari[0]);
    }

    [Fact]
    public void ElindeOlmayanKartAtilamaz()
    {
        var oyun = BosOyun();
        oyun.Eller[0].Add(K(Renk.Maca, 4));
        Assert.Throws<InvalidOperationException>(() => oyun.HamleYap(K(Renk.Kupa, 4)));
    }

    [Fact]
    public void KapaliKartlarAlininacaAcilir()
    {
        var oyun = BosOyun();
        oyun.Masa.AddRange(new[] { K(Renk.Kupa, 3), K(Renk.Kupa, 4), K(Renk.Kupa, 6), K(Renk.Maca, 9) });
        oyun.KapaliKart = 3;
        oyun.AcikKartlar.Add(K(Renk.Maca, 9));
        oyun.Eller[0].Add(K(Renk.Karo, 9));
        oyun.Eller[1].Add(K(Renk.Kupa, 2));

        oyun.HamleYap(K(Renk.Karo, 9));

        Assert.Equal(0, oyun.KapaliKart);
        Assert.Contains(K(Renk.Kupa, 4), oyun.AcikKartlar);
    }

    [Fact]
    public void KartPuanlari()
    {
        Assert.Equal(2, PistiOyun.KartPuani(K(Renk.Sinek, 2)));
        Assert.Equal(3, PistiOyun.KartPuani(K(Renk.Karo, 10)));
        Assert.Equal(1, PistiOyun.KartPuani(K(Renk.Kupa, 1)));
        Assert.Equal(1, PistiOyun.KartPuani(K(Renk.Kupa, 11)));
        Assert.Equal(0, PistiOyun.KartPuani(K(Renk.Kupa, 10)));
        Assert.Equal(0, PistiOyun.KartPuani(K(Renk.Kupa, 2)));
    }

    [Fact]
    public void FazlaKartAlana3Puan()
    {
        var oyun = BosOyun();
        oyun.Aldiklari[0].AddRange(new[] { K(Renk.Kupa, 3), K(Renk.Kupa, 4), K(Renk.Karo, 10) });
        oyun.Aldiklari[1].AddRange(new[] { K(Renk.Maca, 3), K(Renk.Sinek, 2) });

        Assert.Equal(3 + 3, oyun.Puan(0));
        Assert.Equal(2, oyun.Puan(1));
    }

    [Fact]
    public void KartSayisiEsitseKimse3Almaz()
    {
        var oyun = BosOyun();
        oyun.Aldiklari[0].Add(K(Renk.Kupa, 3));
        oyun.Aldiklari[1].Add(K(Renk.Maca, 3));

        Assert.Equal(0, oyun.Puan(0));
        Assert.Equal(0, oyun.Puan(1));
        Assert.Equal(-1, oyun.Kazanan());
    }

    [Fact]
    public void OyunSonundaButunKartlarDagitilir()
    {
        var rnd = new Random(11);
        for (int t = 0; t < 200; t++)
        {
            var oyun = new PistiOyun(rnd, t % 2);
            int hamle = 0;
            while (!oyun.Bitti)
            {
                var el = oyun.Eller[oyun.Sira];
                oyun.HamleYap(el[rnd.Next(el.Count)]);
                hamle++;
            }

            Assert.Equal(48, hamle);
            Assert.Empty(oyun.Masa);
            Assert.Equal(52, oyun.Aldiklari[0].Count + oyun.Aldiklari[1].Count);
            // toplam kart puani 4 as + 4 vale + 2 + 3 = 13, fazla kart +3 (esitse 0)
            int pistisiz = oyun.Puan(0) + oyun.Puan(1) - oyun.PistiPuani[0] - oyun.PistiPuani[1];
            Assert.True(pistisiz == 16 || pistisiz == 13);
        }
    }

    [Fact]
    public void MasadaKalanlarSonAlanaGider()
    {
        var oyun = BosOyun();
        oyun.Deste = new Deste(new List<Kart>());
        oyun.Masa.Add(K(Renk.Kupa, 3));
        oyun.SonAlan = 1;
        oyun.Eller[0].Add(K(Renk.Karo, 9));

        oyun.HamleYap(K(Renk.Karo, 9));

        Assert.True(oyun.Bitti);
        Assert.Empty(oyun.Masa);
        Assert.Equal(2, oyun.Aldiklari[1].Count);
    }

    [Fact]
    public void KopyaAsilOyunuDegistirmez()
    {
        var oyun = new PistiOyun(new Random(2), 0);
        var kopya = oyun.Kopyala();
        kopya.HamleYap(kopya.Eller[0][0]);

        Assert.Equal(4, oyun.Eller[0].Count);
        Assert.Equal(0, oyun.Sira);
    }
}
