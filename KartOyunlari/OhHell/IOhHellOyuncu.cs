using KartOyunlari.Ortak;

namespace KartOyunlari.OhHell;

// Oh Hell oyunculari bunu uygular, soz herkes icin ayni kuralla veriliyor
// oyuncu sadece GecerliHamleler icinden kart secmeli, baskasinin eline bakmak yok
public interface IOhHellOyuncu
{
    string Ad { get; }
    Kart KartSec(OhHellOyun oyun, int ben);
}
