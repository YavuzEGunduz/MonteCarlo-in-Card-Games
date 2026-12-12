namespace KartOyunlari.Yirmibir;

public class YirmibirRastgele : IYirmibirOyuncu
{
    private Random rnd;

    public YirmibirRastgele(Random rnd)
    {
        this.rnd = rnd;
    }

    public string Ad => "Rastgele";

    public bool CekilsinMi(YirmibirOyun oyun, int ben)
    {
        return rnd.Next(2) == 0;
    }
}