using KartOyunlari.Ortak;

namespace KartOyunlari.OhHell;

// basit kurallar:
// 1) daha el almam lazimsa: ilk atan bensem en guclu karti at,
//    degilse eli alabilen en kucuk karti at, alamiyorsam en kucugu at
// 2) sozumu doldurduysam: eli almayan en buyuk karti at, hepsi aliyorsa en kucugu at
public class OhHellKural : IOhHellOyuncu
{
    public string Ad => "Kural";

    public Kart KartSec(OhHellOyun oyun, int ben)
    {
        var hamleler = oyun.GecerliHamleler();
        bool istiyorum = oyun.Aldigi[ben] < oyun.Soz[ben];

        // koz olan kart her zaman daha guclu sayilsin
        hamleler = hamleler.OrderBy(k => OhHellOyun.Guc(k) + (k.Renk == oyun.Koz ? 100 : 0)).ToList();
        Kart enKucuk = hamleler[0];
        Kart enBuyuk = hamleler[hamleler.Count - 1];

        if (oyun.Masa.Count == 0)
            return istiyorum ? enBuyuk : enKucuk;

        Kart tutan = oyun.Masa[oyun.EnIyiKart()];
        var alanlar = hamleler.Where(k => oyun.Yener(k, tutan)).ToList();
        var almayanlar = hamleler.Where(k => !oyun.Yener(k, tutan)).ToList();

        if (istiyorum)
            return alanlar.Count > 0 ? alanlar[0] : enKucuk;

        return almayanlar.Count > 0 ? almayanlar[almayanlar.Count - 1] : enKucuk;
    }
}
