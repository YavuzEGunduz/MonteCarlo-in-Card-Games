using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

// konsoldan oynayan insan oyuncu
public class InsanOyuncu : IOyuncu
{
    public string Ad => "Insan";

    public Kart KartSec(PistiOyun oyun, int ben)
    {
        var el = oyun.Eller[ben];

        Console.WriteLine();
        string ust = oyun.MasaUstu == null ? "boş" : oyun.MasaUstu.ToString();
        Console.WriteLine("Masa: " + ust + "  (masada " + oyun.Masa.Count + " kart, destede " + oyun.Deste.Sayi + ")");
        Console.WriteLine("Elin:");
        for (int i = 0; i < el.Count; i++)
            Console.WriteLine("  " + (i + 1) + ") " + el[i]);

        while (true)
        {
            Console.Write("Hangi kart? ");
            string s = Console.ReadLine();
            if (s == null) return el[0];

            if (int.TryParse(s, out int no) && no >= 1 && no <= el.Count)
                return el[no - 1];

            Console.WriteLine("1 ile " + el.Count + " arasinda bir sayi gir.");
        }
    }
}
