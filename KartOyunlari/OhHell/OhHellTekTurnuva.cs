using System.Text;
using KartOyunlari.Pisti;

namespace KartOyunlari.OhHell;

public class OhHellTekSonucu
{
    public string Tek, Diger;
    public int OyunSayisi;
    public int Birinci, Ortak, Gecildi;     // tek basina birinci, ortak birinci, birinci olamadi
    public double BirincilikPayi;           // ortak birincilikte 1/k sayiliyor (k = ortak sayisi)
    public double OrtPuanTek, OrtPuanDiger; // oyuncu basina, bir oyun = 4 el
    public double TutturmaTek, TutturmaDiger;

    public double KazanmaOrani => BirincilikPayi / OyunSayisi;

    // 4 oyuncu var, hepsi esit olsa oran %25 olurdu. z buna gore
    public double Z => (KazanmaOrani - 0.25) / Math.Sqrt(0.25 * 0.75 / OyunSayisi);
}

// 1'e 3: masada 1 tane tek, 3 tane diger var. tek olanin koltugu her oyunda degisiyor
// 4 elin sonunda en cok puani olan kazanir (herkes kendi puaniyla, takim yok)
public class OhHellTekTurnuva
{
    public static OhHellTekSonucu Oynat(IOhHellOyuncu tek, IOhHellOyuncu diger, int oyunSayisi, Random rnd, string csvYolu)
    {
        var sonuc = new OhHellTekSonucu { Tek = tek.Ad, Diger = diger.Ad, OyunSayisi = oyunSayisi };

        var csv = new StringBuilder();
        csv.AppendLine("oyun;koltuk;tek_puan;diger_ort_puan;tek_tutan;diger_tutan;birincilik_payi");

        int elSayisi = OhHellTurnuva.ElSayisi;
        int toplamTek = 0, toplamDiger = 0;
        int tutanTek = 0, tutanDiger = 0;

        for (int n = 0; n < oyunSayisi; n++)
        {
            int koltuk = n % 4;
            int[] puan = new int[4];
            int[] tutan = new int[4];

            for (int el = 0; el < elSayisi; el++)
            {
                var oyun = new OhHellOyun(rnd, el);
                while (!oyun.Bitti)
                {
                    int s = oyun.Sira;
                    IOhHellOyuncu oyuncu = s == koltuk ? tek : diger;
                    oyun.HamleYap(oyuncu.KartSec(oyun, s));
                }

                for (int i = 0; i < 4; i++)
                {
                    puan[i] += oyun.Puan(i);
                    if (oyun.Tuttu(i)) tutan[i]++;
                }
            }

            // birincilik: ortak birinci varsa 1 puani paylasiyorlar
            int enCok = puan.Max();
            int kacBirinci = puan.Count(p => p == enCok);
            double pay = 0;
            if (puan[koltuk] < enCok)
                sonuc.Gecildi++;
            else
            {
                pay = 1.0 / kacBirinci;
                if (kacBirinci == 1) sonuc.Birinci++;
                else sonuc.Ortak++;
            }
            sonuc.BirincilikPayi += pay;

            int digerPuan = puan.Sum() - puan[koltuk];
            int digerTutan = tutan.Sum() - tutan[koltuk];
            toplamTek += puan[koltuk];
            toplamDiger += digerPuan;
            tutanTek += tutan[koltuk];
            tutanDiger += digerTutan;

            csv.AppendLine(string.Join(";", n + 1, koltuk, puan[koltuk], Turnuva.Yaz(digerPuan / 3.0),
                tutan[koltuk], digerTutan, Turnuva.Yaz(pay)));
        }

        sonuc.OrtPuanTek = (double)toplamTek / oyunSayisi;
        sonuc.OrtPuanDiger = toplamDiger / 3.0 / oyunSayisi;
        sonuc.TutturmaTek = (double)tutanTek / (elSayisi * oyunSayisi);
        sonuc.TutturmaDiger = tutanDiger / (3.0 * elSayisi * oyunSayisi);

        if (csvYolu != null)
            File.WriteAllText(csvYolu, csv.ToString());

        return sonuc;
    }
}
