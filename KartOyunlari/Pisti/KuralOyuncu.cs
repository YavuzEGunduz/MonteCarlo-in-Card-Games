using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

// basit kurallar:
// 1) masadaki ustteki kartla ayni degerde kart varsa onu at (yigini al)
// 2) masada 3+ kart ya da puanli kart varsa ve vale varsa valeyi at
// 3) yoksa vale disindaki en az puanli karti at
public class KuralOyuncu : IOyuncu
{
    public string Ad => "Kural";

    public Kart KartSec(PistiOyun oyun, int ben)
    {
        var el = oyun.Eller[ben];
        Kart ust = oyun.MasaUstu;

        if (ust != null)
        {
            foreach (Kart k in el)
                if (k.Deger == ust.Deger)
                    return k;

            Kart vale = el.FirstOrDefault(k => k.Deger == 11);
            if (vale != null && (oyun.Masa.Count >= 3 || MasadaPuanVar(oyun)))
                return vale;
        }

        Kart secilen = null;
        foreach (Kart k in el)
        {
            if (k.Deger == 11) continue;
            if (secilen == null || PistiOyun.KartPuani(k) < PistiOyun.KartPuani(secilen))
                secilen = k;
        }

        // elde sadece vale kaldiysa
        if (secilen == null)
            secilen = el[0];

        return secilen;
    }

    // sadece acik kartlara bakiyoruz, kapalilari bilmiyoruz
    private bool MasadaPuanVar(PistiOyun oyun)
    {
        for (int i = oyun.KapaliKart; i < oyun.Masa.Count; i++)
            if (PistiOyun.KartPuani(oyun.Masa[i]) > 0)
                return true;
        return false;
    }
}
