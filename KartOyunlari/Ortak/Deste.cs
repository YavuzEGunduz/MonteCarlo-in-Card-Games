namespace KartOyunlari.Ortak;

public class Deste
{
    private List<Kart> kartlar;

    // 52 kartlik tam deste
    public Deste()
    {
        kartlar = TumKartlar();
    }

    // belli bir siradaki kartlarla deste (testler ve MCTS icin)
    // listenin sonundaki kart en ustteki kart
    public Deste(List<Kart> kartlar)
    {
        this.kartlar = new List<Kart>(kartlar);
    }

    public int Sayi => kartlar.Count;

    public static List<Kart> TumKartlar()
    {
        var liste = new List<Kart>();
        foreach (Renk r in Enum.GetValues(typeof(Renk)))
            for (int d = 1; d <= 13; d++)
                liste.Add(new Kart(r, d));
        return liste;
    }

    // Fisher-Yates karistirma
    public void Karistir(Random rnd)
    {
        Karistir(kartlar, rnd);
    }

    public static void Karistir(List<Kart> liste, Random rnd)
    {
        for (int i = liste.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1); // 0..i1
            Kart gecici = liste[i];
            liste[i] = liste[j];
            liste[j] = gecici;
        }
    }

    public Kart Cek()
    {
        if (kartlar.Count == 0)
            throw new InvalidOperationException("Destede kart kalmadi");

        Kart ust = kartlar[kartlar.Count - 1];
        kartlar.RemoveAt(kartlar.Count - 1);
        return ust;
    }

    //n tane destenin birlikte karistirildigi kutu (21 icin, kumarhanedeki gibi)
    public static Deste CokDeste(int n)
    {
        var liste = new List<Kart>();
        for (int i = 0; i < n; i++)
            liste.AddRange(TumKartlar());
        return new Deste(liste);
    }

    public List<Kart> Kartlar() => new List<Kart>(kartlar);

    public Deste Kopyala() => new Deste(kartlar);
}
