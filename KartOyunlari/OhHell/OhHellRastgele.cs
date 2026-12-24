using KartOyunlari.Ortak;

namespace KartOyunlari.OhHell;

public class OhHellRastgele : IOhHellOyuncu
{
    private Random rnd;

    public OhHellRastgele(Random rnd)
    {
        this.rnd = rnd;
    }

    public string Ad => "Rastgele";

    public Kart KartSec(OhHellOyun oyun, int ben)
    {
        var hamleler = oyun.GecerliHamleler();
        return hamleler[rnd.Next(hamleler.Count)];
    }
}
