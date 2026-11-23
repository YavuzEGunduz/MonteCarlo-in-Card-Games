using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

public class RastgeleOyuncu : IOyuncu
{
    private Random rnd;

    public RastgeleOyuncu(Random rnd)
    {
        this.rnd = rnd;
    }

    public string Ad => "Rastgele";

    public Kart KartSec(PistiOyun oyun, int ben)
    {
        var el = oyun.Eller[ben];
        return el[rnd.Next(el.Count)];
    }
}
