using KartOyunlari.Ortak;

namespace KartOyunlari.Pisti;

// butun oyuncular bunu uygular (rastgele, kural, mcts)
// oyuncu sadece kendi elini ve acik kartlari kullanmali, rakibin eline bakmak yok
public interface IOyuncu
{
    string Ad { get; }
    Kart KartSec(PistiOyun oyun, int ben);
}
