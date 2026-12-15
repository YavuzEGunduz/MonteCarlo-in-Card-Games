using System.Diagnostics;
using System.Text;
using KartOyunlari.Ortak;
using KartOyunlari.Pisti;

namespace KartOyunlari.Yirmibir;

//Pisti turnuvasinin aynisi, sonuc sinifi da ortak (TurnuvaSonucu)
//puan yerine el toplami yaziliyor (patlayan icin 0)
public class YirmibirTurnuva
{
    //desteSayisi 0 ise her el yeni tek deste (eski hali)
    //1 ve ustu ise o kadar desteli kutu eller arasinda devam eder, ceyregi kalinca yenilenir
    public static TurnuvaSonucu Oynat(IYirmibirOyuncu o1, IYirmibirOyuncu o2, int oyunSayisi, Random rnd, string csvYolu, int desteSayisi = 0)
    {
        var sonuc = new TurnuvaSonucu { Oyuncu1 = o1.Ad, Oyuncu2 = o2.Ad, OyunSayisi = oyunSayisi };
        IYirmibirOyuncu[] oyuncular = { o1, o2 };

        var csv = new StringBuilder();
        Deste kutu = null;
        csv.AppendLine("oyun;baslayan;toplam1;toplam2;kazanan;ort_hamle_ms1;ort_hamle_ms2");

        double[] toplamMs = new double[2];
        int[] hamleSayisi = new int[2];
        double[] enUzun = new double[2];
        long toplamPuan1 = 0, toplamPuan2 = 0;

        var genelSure = Stopwatch.StartNew();
        var sw = new Stopwatch();

        for (int n = 0; n < oyunSayisi; n++)
        {
            int baslayan = n % 2;
            
            YirmibirOyun oyun;
            if (desteSayisi == 0)
                oyun = new YirmibirOyun(rnd, baslayan);
            else
            {
                if (kutu == null || kutu.Sayi < desteSayisi * 52 / 4)
                {
                    kutu = Deste.CokDeste(desteSayisi);
                    kutu.Karistir(rnd);
                }
                oyun = new YirmibirOyun(kutu, baslayan);
            }
            double[] buOyunMs = new double[2];
            int[] buOyunHamle = new int[2];

            while (!oyun.Bitti)
            {
                int s = oyun.Sira;
                sw.Restart();
                bool cek = oyuncular[s].CekilsinMi(oyun, s);
                sw.Stop();

                double ms = sw.Elapsed.TotalMilliseconds;
                buOyunMs[s] += ms;
                buOyunHamle[s]++;
                if (ms > enUzun[s]) enUzun[s] = ms;

                oyun.HamleYap(cek);
            }

            int p1 = oyun.Patladi(0) ? 0 : oyun.Toplam(0);
            int p2 = oyun.Patladi(1) ? 0 : oyun.Toplam(1);
            int kazanan = oyun.Kazanan();
            if (kazanan == 0) sonuc.Galibiyet1++;
            else if (kazanan == 1) sonuc.Galibiyet2++;
            else sonuc.Beraberlik++;

            toplamPuan1 += p1;
            toplamPuan2 += p2;
            for (int i = 0; i < 2; i++)
            {
                toplamMs[i] += buOyunMs[i];
                hamleSayisi[i] += buOyunHamle[i];
            }

            //ilk oynayan patlarsa ikinci hic oynamiyor, 0'a bolme olmasin
            double ms1 = buOyunHamle[0] > 0 ? buOyunMs[0] / buOyunHamle[0] : 0;
            double ms2 = buOyunHamle[1] > 0 ? buOyunMs[1] / buOyunHamle[1] : 0;

            string kazananAd = kazanan == -1 ? "berabere" : oyuncular[kazanan].Ad;
            csv.AppendLine(string.Join(";", n + 1, oyuncular[baslayan].Ad, p1, p2, kazananAd,
                Turnuva.Yaz(ms1), Turnuva.Yaz(ms2)));
        }

        genelSure.Stop();

        sonuc.OrtPuan1 = (double)toplamPuan1 / oyunSayisi;
        sonuc.OrtPuan2 = (double)toplamPuan2 / oyunSayisi;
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