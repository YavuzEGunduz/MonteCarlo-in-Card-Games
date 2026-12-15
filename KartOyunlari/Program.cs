using System.Text;
using KartOyunlari.Pisti;
using KartOyunlari.Yirmibir;

Console.OutputEncoding = Encoding.UTF8;

int oyunSayisi = 500;
int tohum = 42;
if (args.Length > 0) int.TryParse(args[0], out oyunSayisi);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== PİŞTİ =====");
    Console.WriteLine("===== KART OYUNLARI =====");
    Console.WriteLine("1 - Turnuva (tüm eşleşmeler, " + oyunSayisi + " oyun)");
    Console.WriteLine("2 - Tek oyun izle (Kural vs MCTS)");
    Console.WriteLine("3 - MCTS'e karşı oyna");
    Console.WriteLine("4 - 21 turnuvası (" + oyunSayisi + " oyun)");
    Console.WriteLine("5 - 21 çok desteli deney (kart sayan MCTS)");
    Console.WriteLine("6 - 21 durma esigi deneyi (12-19)");
    Console.WriteLine("0 - Çıkış");
    Console.Write("Seçim: ");
    string secim = Console.ReadLine();

    if (secim == "1")
        TumTurnuvalar();
    else if (secim == "2")
        TekOyun();
    else if (secim == "3")
        InsanaKarsi();
    else if (secim == "4")
        YirmibirTurnuvalari();
    else if (secim == "5")
        CokDesteDeneyi();
    else if (secim == "6")
        EsikDeneyi();
    else if (secim == "0" || secim == null)
        break;
}

void TumTurnuvalar()
{
    var rnd = new Random(tohum);
    Directory.CreateDirectory("sonuclar");

    var eslesmeler = new List<(IOyuncu, IOyuncu)>
    {
        (new KuralOyuncu(), new RastgeleOyuncu(rnd)),
        (new MctsOyuncu(rnd), new RastgeleOyuncu(rnd)),
        (new MctsOyuncu(rnd), new KuralOyuncu()),
    };

    var ozet = new StringBuilder();
    ozet.AppendLine("oyuncu1;oyuncu2;oyun;galibiyet1;galibiyet2;berabere;kazanma_orani1;z;ort_puan1;ort_puan2;ort_hamle_ms1;ort_hamle_ms2;en_uzun_ms1;en_uzun_ms2;oyun_sn");

    foreach (var (a, b) in eslesmeler)
    {
        Console.WriteLine();
        Console.WriteLine(a.Ad + " vs " + b.Ad + " oynaniyor...");
        string dosya = Path.Combine("sonuclar", "pisti_" + a.Ad + "_" + b.Ad + ".csv");
        var s = Turnuva.Oynat(a, b, oyunSayisi, rnd, dosya);

        Console.WriteLine($"  {s.Oyuncu1}: {s.Galibiyet1} galibiyet, {s.Oyuncu2}: {s.Galibiyet2} galibiyet, berabere: {s.Beraberlik}");
        Console.WriteLine($"  {s.Oyuncu1} kazanma oranı: %{s.KazanmaOrani1 * 100:0.0}  (z = {s.Z:0.00})");
        Console.WriteLine($"  ort. puan: {s.OrtPuan1:0.0} - {s.OrtPuan2:0.0}");
        Console.WriteLine($"  ort. hamle süresi (ms): {s.OrtHamleMs1:0.000} - {s.OrtHamleMs2:0.000}, en uzun: {s.EnUzunHamleMs1:0.0} - {s.EnUzunHamleMs2:0.0}");
        Console.WriteLine($"  saniyede oyun: {s.OyunSaniye:0.0}");
        Console.WriteLine("  -> " + dosya);

        ozet.AppendLine(string.Join(";", s.Oyuncu1, s.Oyuncu2, s.OyunSayisi, s.Galibiyet1, s.Galibiyet2, s.Beraberlik,
            Turnuva.Yaz(s.KazanmaOrani1), Turnuva.Yaz(s.Z), Turnuva.Yaz(s.OrtPuan1), Turnuva.Yaz(s.OrtPuan2),
            Turnuva.Yaz(s.OrtHamleMs1), Turnuva.Yaz(s.OrtHamleMs2), Turnuva.Yaz(s.EnUzunHamleMs1),
            Turnuva.Yaz(s.EnUzunHamleMs2), Turnuva.Yaz(s.OyunSaniye)));
    }

    File.WriteAllText(Path.Combine("sonuclar", "ozet.csv"), ozet.ToString());
    Console.WriteLine();
    Console.WriteLine("Özet: sonuclar/ozet.csv");
}

void TekOyun()
{
    var rnd = new Random();
    IOyuncu[] oyuncular = { new KuralOyuncu(), new MctsOyuncu(rnd) };
    var oyun = new PistiOyun(rnd, rnd.Next(2));

    while (!oyun.Bitti)
    {
        int s = oyun.Sira;
        string ust = oyun.MasaUstu == null ? "boş" : oyun.MasaUstu.ToString();
        var kart = oyuncular[s].KartSec(oyun, s);
        int pistiOnce = oyun.PistiSayisi[s];
        int masaOnce = oyun.Masa.Count;

        oyun.HamleYap(kart);

        string not = "";
        if (oyun.PistiSayisi[s] > pistiOnce) not = "  PİŞTİ!";
        else if (oyun.Masa.Count == 0 && masaOnce > 0) not = "  (" + (masaOnce + 1) + " kart aldı)";
        Console.WriteLine($"{oyuncular[s].Ad,-6} masa: {ust,-10} attı: {kart}{not}");
    }

    Console.WriteLine();
    Console.WriteLine($"{oyuncular[0].Ad}: {oyun.Puan(0)} puan ({oyun.Aldiklari[0].Count} kart, {oyun.PistiSayisi[0]} pişti)");
    Console.WriteLine($"{oyuncular[1].Ad}: {oyun.Puan(1)} puan ({oyun.Aldiklari[1].Count} kart, {oyun.PistiSayisi[1]} pişti)");
    int k = oyun.Kazanan();
    Console.WriteLine(k == -1 ? "Berabere" : "Kazanan: " + oyuncular[k].Ad);
}

void InsanaKarsi()
{
    var rnd = new Random();
    IOyuncu[] oyuncular = { new InsanOyuncu(), new MctsOyuncu(rnd) };
    var oyun = new PistiOyun(rnd, rnd.Next(2));
    Console.WriteLine(oyun.Sira == 0 ? "Sen başlıyorsun." : "MCTS başlıyor.");

    while (!oyun.Bitti)
    {
        int s = oyun.Sira;
        int pistiOnce = oyun.PistiSayisi[s];
        int masaOnce = oyun.Masa.Count;
        var kart = oyuncular[s].KartSec(oyun, s);
        oyun.HamleYap(kart);

        string kim = s == 0 ? "Sen attın: " : "MCTS attı: ";
        string not = "";
        if (oyun.PistiSayisi[s] > pistiOnce) not = "  PİŞTİ!";
        else if (oyun.Masa.Count == 0 && masaOnce > 0) not = "  (" + (masaOnce + 1) + " kart aldı)";
        Console.WriteLine(kim + kart + not);
    }

    Console.WriteLine();
    Console.WriteLine($"Sen: {oyun.Puan(0)} puan ({oyun.Aldiklari[0].Count} kart, {oyun.PistiSayisi[0]} pişti)");
    Console.WriteLine($"MCTS: {oyun.Puan(1)} puan ({oyun.Aldiklari[1].Count} kart, {oyun.PistiSayisi[1]} pişti)");
    int k = oyun.Kazanan();
    Console.WriteLine(k == -1 ? "Berabere" : (k == 0 ? "Kazandın!" : "MCTS kazandı"));
}


void YirmibirTurnuvalari()
{
    var rnd = new Random(tohum);
    Directory.CreateDirectory("sonuclar");

    var eslesmeler = new List<(IYirmibirOyuncu, IYirmibirOyuncu)>
    {
        (new YirmibirKural(), new YirmibirRastgele(rnd)),
        (new YirmibirMcts(rnd), new YirmibirRastgele(rnd)),
        (new YirmibirMcts(rnd), new YirmibirKural()),
    };

    foreach (var (a, b) in eslesmeler)
    {
        Console.WriteLine();
        Console.WriteLine("21: " + a.Ad + " vs " + b.Ad + " oynaniyor...");
        string dosya = Path.Combine("sonuclar", "yirmibir_" + a.Ad + "_" + b.Ad + ".csv");
        var s = YirmibirTurnuva.Oynat(a, b, oyunSayisi, rnd, dosya);

        Console.WriteLine($"  {s.Oyuncu1}: {s.Galibiyet1} galibiyet, {s.Oyuncu2}: {s.Galibiyet2} galibiyet, berabere: {s.Beraberlik}");
        Console.WriteLine($"  {s.Oyuncu1} kazanma oranı: %{s.KazanmaOrani1 * 100:0.0}  (z = {s.Z:0.00})");
        Console.WriteLine($"  ort. el toplamı: {s.OrtPuan1:0.0} - {s.OrtPuan2:0.0}");
        Console.WriteLine($"  ort. hamle süresi (ms): {s.OrtHamleMs1:0.000} - {s.OrtHamleMs2:0.000}");
        Console.WriteLine("  -> " + dosya);
    }   
}

void CokDesteDeneyi()
{
    var rnd = new Random(tohum);
    int n = 10000;
    Console.WriteLine();
    Console.WriteLine("21: 3 desteli kutu, " + n + " oyun, rakip Kural");

    foreach (bool sayar in new[] { false, true })
    {
        var mcts = new YirmibirMcts(rnd) { KartSayar = sayar };
        var s = YirmibirTurnuva.Oynat(mcts, new YirmibirKural(), n, rnd, null, 3);
        Console.WriteLine($"  {s.Oyuncu1}: kazanma oranı %{s.KazanmaOrani1 * 100:0.0}  (z = {s.Z:0.00})");
    }
}


void EsikDeneyi()
{
    var rnd = new Random(tohum);
    int n = 100000; //kural ve rastgele hizli
    int nMcts = 20000; //mcts  cok yavas, 20000 ile 1-2 dakika surer ama daha dogru sonuc

    // rakipler: farkli esiklerde duran kurallar, rastgele ve mcts
    var rakipler = new List<IYirmibirOyuncu>();
    for (int e = 12; e <= 19; e++)
        rakipler.Add(new YirmibirKural { Esik = e });
    rakipler.Add(new YirmibirRastgele(rnd));
    rakipler.Add(new YirmibirMcts(rnd));

    Console.WriteLine();
    Console.WriteLine("21: kac toplamda durmak en iyi? (MCTS'e karsi " + nMcts + ", digerlerine " + n + " oyun)");
    Console.Write("  rakip \\ ben ");
    for (int ben = 12; ben <= 19; ben++)
        Console.Write($"{ben,7}");
    Console.WriteLine("   en iyi");

    foreach (var rakip in rakipler)
    {
        Console.Write($"  {rakip.Ad,-12}");
        int oyun = rakip is YirmibirMcts ? nMcts : n;
        int enIyi = 0;
        double enIyiOran = 0;
        for (int ben = 12; ben <= 19; ben++)
        {
            var s = YirmibirTurnuva.Oynat(new YirmibirKural { Esik = ben }, rakip, oyun, rnd, null);
            Console.Write($"{s.KazanmaOrani1 * 100,7:0.0}");
            if (s.KazanmaOrani1 > enIyiOran)
            {
                enIyiOran = s.KazanmaOrani1;
                enIyi = ben;
            }
        }
        Console.WriteLine($"   {enIyi} (%{enIyiOran * 100:0.0})");
    }
}


