using KartOyunlari.Ortak;

namespace KartOyunlari.Yirmibir;

// 21 kural motoru (2 kisilik, ikinci oynayan kasa gibi)
// - herkese 2 kart, ilk kart kapali (rakip goremez), digerleri acik
// - baslayan oyuncu once oynar: kart ceker ya da durur
// - 21'i gecen patlar ve kaybeder, patlayan olursa oyun hemen biter
// - ikisi de durunca 21'e yakin olan kazanir, esitse berabere
// - As 1 ya da 11, Vale/Kiz/Papaz 10
public class YirmibirOyun
{
    public Deste Deste;
    public List<Kart>[] Eller = { new List<Kart>(), new List<Kart>() };
    public bool[] Durdu = new bool[2];
    public int Sira;
    public bool Bitti;

    public YirmibirOyun(Random rnd, int baslayan)
    {
        Deste = new Deste();
        Deste.Karistir(rnd);
        Baslat(baslayan);
    }

    public YirmibirOyun(Deste deste, int baslayan)
    {
        Deste = deste;
        Baslat(baslayan);
    }

    private YirmibirOyun() { }

    private void Baslat(int baslayan)
    {
        for (int i = 0; i < 2; i++)
        {
            Eller[0].Add(Deste.Cek());
            Eller[1].Add(Deste.Cek());
        }
        Sira = baslayan;
    }

    public static int KartDegeri(Kart k)
    {
        if (k.Deger > 10) return 10;
        return k.Deger; // as burada 1
    }

    // as varsa ve patlatmiyorsa bir asi 11 say
    public static int Toplam(List<Kart> el)
    {
        int toplam = 0;
        bool asVar = false;
        foreach (Kart k in el)
        {
            toplam += KartDegeri(k);
            if (k.Deger == 1) asVar = true;
        }
        if (asVar && toplam + 10 <= 21)
            toplam += 10;
        return toplam;
    }

    public int Toplam(int oyuncu) => Toplam(Eller[oyuncu]);

    public bool Patladi(int oyuncu) => Toplam(oyuncu) > 21;

    // rakibin gordugu kartlar (ilk kart haric)
    public List<Kart> AcikKartlar(int oyuncu) => Eller[oyuncu].Skip(1).ToList();

    // true = kart cek, false = dur
    public void HamleYap(bool cek)
    {
        if (Bitti)
            throw new InvalidOperationException("Oyun bitti");

        if (cek)
            Eller[Sira].Add(Deste.Cek());
        else
            Durdu[Sira] = true;

        if (Patladi(Sira))
        {
            Bitti = true;
            return;
        }

        if (Durdu[Sira])
        {
            if (Durdu[1 - Sira])
                Bitti = true;
            else
                Sira = 1 - Sira;
        }
    }

    // 0 veya 1 kazanan, -1 berabere
    public int Kazanan()
    {
        if (Patladi(0)) return 1;
        if (Patladi(1)) return 0;
        int t0 = Toplam(0), t1 = Toplam(1);
        if (t0 > t1) return 0;
        if (t1 > t0) return 1;
        return -1;
    }

    public YirmibirOyun Kopyala()
    {
        var y = new YirmibirOyun();
        y.Deste = Deste.Kopyala();
        y.Eller = new[] { new List<Kart>(Eller[0]), new List<Kart>(Eller[1]) };
        y.Durdu = (bool[])Durdu.Clone();
        y.Sira = Sira;
        y.Bitti = Bitti;
        return y;
    }
}