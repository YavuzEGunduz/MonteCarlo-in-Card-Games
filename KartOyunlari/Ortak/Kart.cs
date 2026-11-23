namespace KartOyunlari.Ortak;

public enum Renk { Sinek, Karo, Kupa, Maca }

public class Kart
{
    // 1 = As, 11 = Vale, 12 = Kiz, 13 = Papaz
    public Renk Renk { get; }
    public int Deger { get; }

    public Kart(Renk renk, int deger)
    {
        if (deger < 1 || deger > 13)
            throw new ArgumentException("Kart degeri 1-13 arasinda olmali: " + deger);

        Renk = renk;
        Deger = deger;
    }

    // 0-51 arasi numara, kartlari ayirt etmek icin
    public int No => (int)Renk * 13 + (Deger - 1);

    public override bool Equals(object obj)
    {
        return obj is Kart k && k.Renk == Renk && k.Deger == Deger;
    }

    public override int GetHashCode() => No;

    public override string ToString()
    {
        string d;
        switch (Deger)
        {
            case 1: d = "As"; break;
            case 11: d = "Vale"; break;
            case 12: d = "Kız"; break;
            case 13: d = "Papaz"; break;
            default: d = Deger.ToString(); break;
        }

        string r = Renk switch
        {
            Renk.Sinek => "Sinek",
            Renk.Karo => "Karo",
            Renk.Kupa => "Kupa",
            _ => "Maça"
        };

        return r + " " + d;
    }
}
