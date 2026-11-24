# KartOyunlari

BSM 498 Bitirme Çalışması - Monte Carlo Ağaç Araması ile Kart Oyunlarında Yapay Zekâ Oyuncusu

Şu an sadece Pişti var. 21 sonra eklenecek.

## Klasörler
- `KartOyunlari/Ortak` : Kart, Deste (Fisher-Yates karıştırma)
- `KartOyunlari/Pisti` : Pişti kural motoru, oyuncular (Rastgele, Kural, MCTS), turnuva
- `KartOyunlari.Tests` : xUnit testleri

## Çalıştırma
```
dotnet run -c Release --project KartOyunlari          (500 oyun)
dotnet run -c Release --project KartOyunlari -- 100   (100 oyun)
dotnet test
```
Menüde 3 seçilirse konsoldan MCTS'e karşı oynanır.

Turnuva sonuçları `sonuclar/` klasörüne csv olarak yazılır (ayraç `;`, Excel'de direkt açılıyor).

## MCTS
- UCT, c = √2
- her hamlede 10 determinizasyon x 100 iterasyon (toplam 1000)
- determinizasyon: rakibin eli, masadaki kapalı kartlar ve deste bilinmiyor, görülen kartlarla çelişmeyecek şekilde rastgele dağıtılıyor
- simülasyon rastgele, en çok ziyaret edilen kart oynanıyor
