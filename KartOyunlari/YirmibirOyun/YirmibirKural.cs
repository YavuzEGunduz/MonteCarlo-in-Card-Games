namespace KartOyunlari.Yirmibir;

// kasa kurali gibi:
// 1) 11 ve alti ise cek (patlamak imkansiz)
// 2) rakip durduysa ve acik kartlari bile benden fazlaysa cek (zaten kaybediyorum)
// 3) 17'den azsa cek, yoksa dur
public class YirmibirKural : IYirmibirOyuncu
{
    public string Ad => "Kural";

    public bool CekilsinMi(YirmibirOyun oyun, int ben)
    {
        int benim = oyun.Toplam(ben);
        int rakip = 1 - ben;

        if (benim <= 11)
            return true;

        if (oyun.Durdu[rakip])
        {
            int rakipAcik = YirmibirOyun.Toplam(oyun.AcikKartlar(rakip));
            if (rakipAcik > benim)
                return true;
        }

        return benim < 17;
    }
}