using KartOyunlari.Ortak;

namespace KartOyunlari.OhHell;

// Oh Hell kural motoru (4 kisilik, tek el)
// - herkese 7 kart, sonra desteden 1 kart acilir, onun rengi koz
// - herkes kac el alacagini soyler (soz), soz herkes icin ayni basit kuralla veriliyor
// - dagitanin solundaki ilk karti atar, renge uymak zorunlu, yoksa istedigini atar
// - koz varsa en buyuk koz, yoksa ilk atilan renkten en buyuk kart eli alir
// - eli alan bir sonraki ele baslar
// - sozunu tam tutturan 10 + soz puan alir, tutturamayan 0
public class OhHellOyun
{
    public const int KartSayisi = 7;

    public List<Kart>[] Eller = new List<Kart>[4];
    public Kart KozKarti;
    public Renk Koz;
    public int[] Soz = new int[4];
    public int[] Aldigi = new int[4];
    public List<Kart> Masa = new List<Kart>();     // ortadaki el (en fazla 4 kart)
    public int MasaBaslayan;                       // ortadaki ele ilk karti atan
    public int Sira;
    public bool Bitti;

    // herkesin gordugu kartlar (acilan koz karti + oynananlar)
    public List<Kart> AcikKartlar = new List<Kart>();

    // RengiYok[oyuncu, renk]: o oyuncu bu renge uyamadi, demek ki elinde o renk kalmadi
    public bool[,] RengiYok = new bool[4, 4];

    public OhHellOyun(Random rnd, int dagitan)
    {
        var deste = new Deste();
        deste.Karistir(rnd);
        Baslat(deste, dagitan);
    }

    public OhHellOyun(Deste deste, int dagitan)
    {
        Baslat(deste, dagitan);
    }

    private OhHellOyun() { }

    private void Baslat(Deste deste, int dagitan)
    {
        for (int i = 0; i < 4; i++)
            Eller[i] = new List<Kart>();

        for (int k = 0; k < KartSayisi; k++)
            for (int i = 1; i <= 4; i++)
                Eller[(dagitan + i) % 4].Add(deste.Cek());

        KozKarti = deste.Cek();
        Koz = KozKarti.Renk;
        AcikKartlar.Add(KozKarti);

        for (int i = 0; i < 4; i++)
            Soz[i] = SozHesapla(Eller[i], Koz);

        Sira = (dagitan + 1) % 4;
        MasaBaslayan = Sira;
    }

    // soz kurali: her As ve Papaz 1 el, As/Papaz olmayan her 2 koz da 1 el
    public static int SozHesapla(List<Kart> el, Renk koz)
    {
        int soz = 0;
        int kozlar = 0;
        foreach (Kart k in el)
        {
            if (k.Deger == 1 || k.Deger == 13)
                soz++;
            else if (k.Renk == koz)
                kozlar++;
        }
        return soz + kozlar / 2;
    }

    // as en buyuk
    public static int Guc(Kart k) => k.Deger == 1 ? 14 : k.Deger;

    // b karti a kartini yener mi (a su an eli tutan kart)
    public bool Yener(Kart b, Kart a)
    {
        if (b.Renk == a.Renk)
            return Guc(b) > Guc(a);
        return b.Renk == Koz;
    }

    // ortadaki eli su an tutan kartin sirasi (Masa icinde)
    public int EnIyiKart()
    {
        int enIyi = 0;
        for (int i = 1; i < Masa.Count; i++)
            if (Yener(Masa[i], Masa[enIyi]))
                enIyi = i;
        return enIyi;
    }

    public List<Kart> GecerliHamleler()
    {
        if (Bitti) return new List<Kart>();

        var el = Eller[Sira];
        if (Masa.Count == 0)
            return new List<Kart>(el);

        // renge uymak zorunlu
        Renk ilk = Masa[0].Renk;
        var uyan = el.Where(k => k.Renk == ilk).ToList();
        if (uyan.Count > 0)
            return uyan;
        return new List<Kart>(el);
    }

    public void HamleYap(Kart kart)
    {
        if (Bitti)
            throw new InvalidOperationException("Oyun bitti");
        if (!GecerliHamleler().Contains(kart))
            throw new InvalidOperationException("Bu kart oynanamaz: " + kart);

        // renge uymadiysa o rengi bitmis, herkes bunu gordu
        if (Masa.Count > 0 && kart.Renk != Masa[0].Renk)
            RengiYok[Sira, (int)Masa[0].Renk] = true;

        Eller[Sira].Remove(kart);
        Masa.Add(kart);
        AcikKartlar.Add(kart);

        if (Masa.Count < 4)
        {
            Sira = (Sira + 1) % 4;
            return;
        }

        // el tamamlandi
        int alan = (MasaBaslayan + EnIyiKart()) % 4;
        Aldigi[alan]++;
        Masa.Clear();
        Sira = alan;
        MasaBaslayan = alan;

        if (Eller[alan].Count == 0)
            Bitti = true;
    }

    public bool Tuttu(int oyuncu) => Aldigi[oyuncu] == Soz[oyuncu];

    public int Puan(int oyuncu) => Tuttu(oyuncu) ? 10 + Soz[oyuncu] : 0;

    public OhHellOyun Kopyala()
    {
        var y = new OhHellOyun();
        for (int i = 0; i < 4; i++)
            y.Eller[i] = new List<Kart>(Eller[i]);
        y.KozKarti = KozKarti;
        y.Koz = Koz;
        y.Soz = (int[])Soz.Clone();
        y.Aldigi = (int[])Aldigi.Clone();
        y.Masa = new List<Kart>(Masa);
        y.MasaBaslayan = MasaBaslayan;
        y.Sira = Sira;
        y.Bitti = Bitti;
        y.AcikKartlar = new List<Kart>(AcikKartlar);
        y.RengiYok = (bool[,])RengiYok.Clone();
        return y;
    }
}
