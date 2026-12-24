using System.Diagnostics;
using System.Text;
using KartOyunlari.Pisti;

namespace KartOyunlari.OhHell;

// Oh Hell 4 kisilik ama karsilastirma iki oyuncu arasinda:
// masaya 2 tane o1, 2 tane o2 oturuyor (o1 o2 o1 o2 diye), her oyun 4 el
// (herkes bir kere dagitiyor). iki koltugun puani toplanip karsilastiriliyor.
// OrtPuan oyuncu basina (iki koltugun ortalamasi)
public class OhHellTurnuva
{
    public static int ElSayisi = 4;

    public static TurnuvaSonucu Oynat(IOhHellOyuncu o1, IOhHellOyuncu o2, int oyunSayisi, Random rnd, string csvYolu)
    {
        var sonuc = new TurnuvaSonucu { Oyuncu1 = o1.Ad, Oyuncu2 = o2.Ad, OyunSayisi = oyunSayisi };

        var csv = new StringBuilder();
        csv.AppendLine("oyun;puan1;puan2;tutan1;tutan2;kazanan;ort_hamle_ms1;ort_hamle_ms2");

        double[] toplamMs = new double[2];
        int[] hamleSayisi = new int[2];
        double[] enUzun = new double[2];
        long toplamPuan1 = 0, toplamPuan2 = 0;
        int[] toplamTutan = new int[2];

        var genelSure = Stopwatch.StartNew();
        var sw = new Stopwatch();

        for (int n = 0; n < oyunSayisi; n++)
        {
            // tek oyunlarda yerleri degistir, kimse hep ayni koltukta olmasin
            int[] taraf = n % 2 == 0 ? new[] { 0, 1, 0, 1 } : new[] { 1, 0, 1, 0 };
            IOhHellOyuncu[] koltuk = new IOhHellOyuncu[4];
            for (int i = 0; i < 4; i++)
                koltuk[i] = taraf[i] == 0 ? o1 : o2;

            int[] puan = new int[2];
            int[] tutan = new int[2];
            double[] buOyunMs = new double[2];
            int[] buOyunHamle = new int[2];

            for (int el = 0; el < ElSayisi; el++)
            {
                var oyun = new OhHellOyun(rnd, el);

                while (!oyun.Bitti)
                {
                    int s = oyun.Sira;
                    int t = taraf[s];
                    sw.Restart();
                    var kart = koltuk[s].KartSec(oyun, s);
                    sw.Stop();

                    double ms = sw.Elapsed.TotalMilliseconds;
                    buOyunMs[t] += ms;
                    buOyunHamle[t]++;
                    if (ms > enUzun[t]) enUzun[t] = ms;

                    oyun.HamleYap(kart);
                }

                for (int i = 0; i < 4; i++)
                {
                    puan[taraf[i]] += oyun.Puan(i);
                    if (oyun.Tuttu(i)) tutan[taraf[i]]++;
                }
            }

            int kazanan = -1;
            if (puan[0] > puan[1]) kazanan = 0;
            else if (puan[1] > puan[0]) kazanan = 1;

            if (kazanan == 0) sonuc.Galibiyet1++;
            else if (kazanan == 1) sonuc.Galibiyet2++;
            else sonuc.Beraberlik++;

            toplamPuan1 += puan[0];
            toplamPuan2 += puan[1];
            for (int i = 0; i < 2; i++)
            {
                toplamTutan[i] += tutan[i];
                toplamMs[i] += buOyunMs[i];
                hamleSayisi[i] += buOyunHamle[i];
            }

            string kazananAd = kazanan == 0 ? o1.Ad : (kazanan == 1 ? o2.Ad : "berabere");
            csv.AppendLine(string.Join(";", n + 1, puan[0], puan[1], tutan[0], tutan[1], kazananAd,
                Turnuva.Yaz(buOyunMs[0] / buOyunHamle[0]), Turnuva.Yaz(buOyunMs[1] / buOyunHamle[1])));
        }

        genelSure.Stop();

        sonuc.OrtPuan1 = toplamPuan1 / 2.0 / oyunSayisi;
        sonuc.OrtPuan2 = toplamPuan2 / 2.0 / oyunSayisi;
        sonuc.Tutturma1 = toplamTutan[0] / (2.0 * ElSayisi * oyunSayisi);
        sonuc.Tutturma2 = toplamTutan[1] / (2.0 * ElSayisi * oyunSayisi);
        sonuc.OrtHamleMs1 = toplamMs[0] / hamleSayisi[0];
        sonuc.OrtHamleMs2 = toplamMs[1] / hamleSayisi[1];
        sonuc.EnUzunHamleMs1 = enUzun[0];
        sonuc.EnUzunHamleMs2 = enUzun[1];
        sonuc.OyunSaniye = oyunSayisi / genelSure.Elapsed.TotalSeconds;

        if (csvYolu != null)
            File.WriteAllText(csvYolu, csv.ToString());

        return sonuc;
    }
}
