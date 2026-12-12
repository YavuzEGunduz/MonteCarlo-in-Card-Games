namespace KartOyunlari.Yirmibir;

// 21 oyunculari bunu uygular
// true donerse kart ceker, false donerse durur
// rakibin ilk (kapali) kartina bakmak yok
public interface IYirmibirOyuncu
{
    string Ad { get; }
    bool CekilsinMi(YirmibirOyun oyun, int ben);
}