using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace KartOyunlari.Pisti;

public class TurnuvaSonucu
{
    public string Oyuncu1, Oyuncu2;
    public int OyunSayisi;
    public int Galibiyet1, Galibiyet2, Beraberlik;
    public double OrtPuan1, OrtPuan2;
    public double OrtHamleMs1, OrtHamleMs2;
    public double EnUzunHamleMs1, EnUzunHamleMs2;
    public double OyunSaniye;   // saniyede oyun sayisi
    public double Tutturma1, Tutturma2;   // sadece Oh Hell icin, sozunu tutturma orani

    // beraberlik yarim galibiyet sayildi
    public double KazanmaOrani1 => (Galibiyet1 + 0.5 * Beraberlik) / OyunSayisi;

    // %50'den farki icin z degeri (|z| > 1.96 ise %95 guvenle anlamli)
    public double Z => (KazanmaOrani1 - 0.5) / Math.Sqrt(0.25 / OyunSayisi);
}

public class Turnuva
{
    // iki oyuncuyu oyunSayisi kez oynatir, baslayan her oyunda degisir
    // her oyunun sonucu csv dosyasina yazilir
    public static TurnuvaSonucu Oynat(IOyuncu o1, IOyuncu o2, int oyunSayisi, Random rnd, string csvYolu)
    {
        var sonuc = new TurnuvaSonucu { Oyuncu1 = o1.Ad, Oyuncu2 = o2.Ad, OyunSayisi = oyunSayisi };
        IOyuncu[] oyuncular = { o1, o2 };

        var csv = new StringBuilder();
        csv.AppendLine("oyun;baslayan;puan1;puan2;pisti1;pisti2;kazanan;ort_hamle_ms1;ort_hamle_ms2");

        double[] toplamMs = new double[2];
        int[] hamleSayisi = new int[2];
        double[] enUzun = new double[2];
        long toplamPuan1 = 0, toplamPuan2 = 0;

        var genelSure = Stopwatch.StartNew();
        var sw = new Stopwatch();

        for (int n = 0; n < oyunSayisi; n++)
        {
            int baslayan = n % 2;
            var oyun = new PistiOyun(rnd, baslayan);
            double[] buOyunMs = new double[2];
            int[] buOyunHamle = new int[2];

            while (!oyun.Bitti)
            {
                int s = oyun.Sira;
                sw.Restart();
                var kart = oyuncular[s].KartSec(oyun, s);
                sw.Stop();

                double ms = sw.Elapsed.TotalMilliseconds;
                buOyunMs[s] += ms;
                buOyunHamle[s]++;
                if (ms > enUzun[s]) enUzun[s] = ms;

                oyun.HamleYap(kart);
            }

            int p1 = oyun.Puan(0), p2 = oyun.Puan(1);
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

            string kazananAd = kazanan == -1 ? "berabere" : oyuncular[kazanan].Ad;
            csv.AppendLine(string.Join(";", n + 1, oyuncular[baslayan].Ad, p1, p2,
                oyun.PistiSayisi[0], oyun.PistiSayisi[1], kazananAd,
                Yaz(buOyunMs[0] / buOyunHamle[0]), Yaz(buOyunMs[1] / buOyunHamle[1])));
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

    // excel turkce ayarda virgul bekliyor
    public static string Yaz(double x) => x.ToString("0.###", new CultureInfo("tr-TR"));
}
