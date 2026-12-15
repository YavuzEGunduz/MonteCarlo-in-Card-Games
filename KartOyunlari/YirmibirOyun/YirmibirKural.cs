namespace KartOyunlari.Yirmibir;

// kasa kurali gibi:
// 1)11 ve alti ise cek (patlamak imkansiz)
// 2)rakip durduysa ve acik kartlari bile benden fazlaysa cek (zaten kaybediyorum)
// 3)17'den azsa cek, yoksa dur
public class YirmibirKural : IYirmibirOyuncu
{
    //bu toplama ulasinca durur (deneyde en iyi 17 cikti , kurpiyer kuralı aynı zamanda)
    public int Esik = 17;

    public string Ad => Esik == 17 ? "Kural" : "Kural" + Esik;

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

        return benim < Esik;
    }
}