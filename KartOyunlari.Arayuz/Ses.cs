using System.Media;

namespace KartOyunlari.Arayuz;

// oyun sonu sesleri. ses dosyasi kullanmiyoruz, notalari kodla uretip
// wav olarak hafizada caliyoruz (telif sorunu yok)
public static class Ses
{
    public static bool Acik = true;

    // calarken silinmesin diye burada tutuyoruz
    private static SoundPlayer calar;

    public static void Kazandi()
    {
        // do mi sol do, yukari cikan notalar
        Cal(new[] { 523, 659, 784, 1047 }, 130);
    }

    public static void Kaybetti()
    {
        // sol mi do, asagi inen notalar
        Cal(new[] { 392, 330, 262 }, 220);
    }

    private static void Cal(int[] notalar, int notaMs)
    {
        if (!Acik)
            return;

        const int ornekHizi = 22050;
        int notaOrnek = ornekHizi * notaMs / 1000;
        var ornekler = new short[notaOrnek * notalar.Length];

        for (int n = 0; n < notalar.Length; n++)
        {
            for (int i = 0; i < notaOrnek; i++)
            {
                double t = (double)i / ornekHizi;
                // basta ve sonda ses yavasca acilip kapansin, yoksa cizirti oluyor
                double zarf = Math.Min(1.0, Math.Min(i, notaOrnek - i) / 300.0);
                double deger = Math.Sin(2 * Math.PI * notalar[n] * t) * zarf * 0.3;
                ornekler[n * notaOrnek + i] = (short)(deger * short.MaxValue);
            }
        }

        calar = new SoundPlayer(WavYap(ornekler, ornekHizi));
        calar.Play(); // arka planda calar, oyunu bekletmez
    }

    // 16 bit mono wav dosyasinin basligi + ornekler
    private static MemoryStream WavYap(short[] ornekler, int ornekHizi)
    {
        var ms = new MemoryStream();
        var w = new BinaryWriter(ms);
        int veriBoyu = ornekler.Length * 2;

        w.Write("RIFF".ToCharArray());
        w.Write(36 + veriBoyu);
        w.Write("WAVE".ToCharArray());
        w.Write("fmt ".ToCharArray());
        w.Write(16);              // fmt bolumunun boyu
        w.Write((short)1);        // PCM
        w.Write((short)1);        // mono
        w.Write(ornekHizi);
        w.Write(ornekHizi * 2);   // saniyedeki byte
        w.Write((short)2);        // ornek basina byte
        w.Write((short)16);       // bit
        w.Write("data".ToCharArray());
        w.Write(veriBoyu);
        foreach (short o in ornekler)
            w.Write(o);

        ms.Position = 0;
        return ms;
    }
}
