using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

// Pisti kural motoru (2 kisilik)
// - basta masaya 4 kart, alttaki 3 kapali, ustteki acik
// - herkese 4 kart, eller bitince deste bitene kadar 4'er kart daha
// - ayni degerdeki kartla ya da Vale ile masadaki yigin alinir
// - masada tek kart varken ayni degerle almak pisti (10), vale ile valeyi almak 20 puan
public class PistiOyun
{
    public Deste Deste;
    public List<Kart>[] Eller = { new List<Kart>(), new List<Kart>() };
    public List<Kart> Masa = new List<Kart>();
    public int KapaliKart;          // masanin altindaki kapali kart sayisi
    public List<Kart>[] Aldiklari = { new List<Kart>(), new List<Kart>() };
    public int[] PistiSayisi = new int[2];
    public int[] PistiPuani = new int[2];
    public int Sira;
    public int SonAlan = -1;
    public bool Bitti;

    // iki oyuncunun da gordugu kartlar (oynananlar + acilan kapali kartlar)
    public List<Kart> AcikKartlar = new List<Kart>();

    public PistiOyun(Random rnd, int baslayan)
    {
        Deste = new Deste();
        Deste.Karistir(rnd);
        Baslat(baslayan);
    }

    public PistiOyun(Deste deste, int baslayan)
    {
        Deste = deste;
        Baslat(baslayan);
    }

    private PistiOyun() { }

    private void Baslat(int baslayan)
    {
        for (int i = 0; i < 4; i++)
            Masa.Add(Deste.Cek());
        KapaliKart = 3;
        AcikKartlar.Add(Masa[3]);

        Dagit();
        Sira = baslayan;
    }

    private void Dagit()
    {
        for (int i = 0; i < 4; i++)
        {
            Eller[0].Add(Deste.Cek());
            Eller[1].Add(Deste.Cek());
        }
    }

    public Kart MasaUstu => Masa.Count > 0 ? Masa[Masa.Count - 1] : null;

    // pistide elindeki her kart oynanabilir
    public List<Kart> GecerliHamleler()
    {
        if (Bitti) return new List<Kart>();
        return new List<Kart>(Eller[Sira]);
    }

    public void HamleYap(Kart kart)
    {
        if (Bitti)
            throw new InvalidOperationException("Oyun bitti");
        if (!Eller[Sira].Remove(kart))
            throw new InvalidOperationException("Oyuncunun elinde bu kart yok: " + kart);

        AcikKartlar.Add(kart);

        bool aldi = false;
        if (Masa.Count > 0)
        {
            Kart ust = MasaUstu;
            if (kart.Deger == ust.Deger || kart.Deger == 11)
            {
                if (Masa.Count == 1 && kart.Deger == ust.Deger)
                {
                    PistiSayisi[Sira]++;
                    PistiPuani[Sira] += kart.Deger == 11 ? 20 : 10;
                }
                YiginiAl(Sira);
                Aldiklari[Sira].Add(kart);
                aldi = true;
            }
        }

        if (!aldi)
            Masa.Add(kart);

        Sira = 1 - Sira;

        if (Eller[0].Count == 0 && Eller[1].Count == 0)
        {
            if (Deste.Sayi > 0)
                Dagit();
            else
                Bitir();
        }
    }

    private void YiginiAl(int oyuncu)
    {
        // kapali kartlar alininca acilir, artik ikimiz de biliyoruz
        for (int i = 0; i < KapaliKart; i++)
            AcikKartlar.Add(Masa[i]);
        KapaliKart = 0;

        Aldiklari[oyuncu].AddRange(Masa);
        Masa.Clear();
        SonAlan = oyuncu;
    }

    private void Bitir()
    {
        // masada kalanlar en son alan oyuncuya gider
        if (Masa.Count > 0 && SonAlan != -1)
            YiginiAl(SonAlan);
        Bitti = true;
    }

    public static int KartPuani(Kart k)
    {
        if (k.Renk == Renk.Sinek && k.Deger == 2) return 2;
        if (k.Renk == Renk.Karo && k.Deger == 10) return 3;
        if (k.Deger == 1 || k.Deger == 11) return 1;
        return 0;
    }

    public int Puan(int oyuncu)
    {
        int puan = PistiPuani[oyuncu];
        foreach (Kart k in Aldiklari[oyuncu])
            puan += KartPuani(k);

        // fazla kart alan 3 puan alir, esitse kimse almaz
        if (Aldiklari[oyuncu].Count > Aldiklari[1 - oyuncu].Count)
            puan += 3;

        return puan;
    }

    // 0 veya 1 kazanan, -1 berabere
    public int Kazanan()
    {
        int p0 = Puan(0), p1 = Puan(1);
        if (p0 > p1) return 0;
        if (p1 > p0) return 1;
        return -1;
    }

    public PistiOyun Kopyala()
    {
        var y = new PistiOyun();
        y.Deste = Deste.Kopyala();
        y.Eller = new[] { new List<Kart>(Eller[0]), new List<Kart>(Eller[1]) };
        y.Masa = new List<Kart>(Masa);
        y.KapaliKart = KapaliKart;
        y.Aldiklari = new[] { new List<Kart>(Aldiklari[0]), new List<Kart>(Aldiklari[1]) };
        y.PistiSayisi = (int[])PistiSayisi.Clone();
        y.PistiPuani = (int[])PistiPuani.Clone();
        y.Sira = Sira;
        y.SonAlan = SonAlan;
        y.Bitti = Bitti;
        y.AcikKartlar = new List<Kart>(AcikKartlar);
        return y;
    }
}
