# KartOyunlari

BSM 498 Bitirme Çalışması - Monte Carlo Ağaç Araması ile Kart Oyunlarında Yapay Zekâ Oyuncusu

Üç oyun var: Pişti, 21 ve Oh Hell. Her oyunda üç tür oyuncu var: Rastgele, Kural ve MCTS.
Bunlar birbirine karşı oynatılıp kazanma oranları karşılaştırılıyor.

## Klasörler
- `KartOyunlari/Ortak` : Kart, Deste (Fisher-Yates karıştırma)
- `KartOyunlari/Pisti` : Pişti kuralları, oyuncular, turnuva
- `KartOyunlari/YirmibirOyun` : 21 kuralları, oyuncular, turnuva
- `KartOyunlari/OhHell` : Oh Hell kuralları (4 kişilik, 7 kart), oyuncular, turnuva
- `KartOyunlari.Arayuz` : masaüstü arayüz (WinForms)
- `KartOyunlari.Tests` : xUnit testleri

## Çalıştırma
Arayüz (sadece Windows):
```
dotnet run --project KartOyunlari.Arayuz
```
Sekmeler: Pişti, 21, Oh Hell, Turnuva (sonuç tablosu ve grafik). Oyun sekmelerinde alttaki oyuncu "Sen" ise bota karşı oynanır, bot seçilirse botlar oynar ve Başlat ya da Tek hamle ile izlenir.
Oh Hell turnuvası iki şekilde oynanıyor: 2'ye 2 (şans %50) ve 1'e 3 (tek oyuncu 3 rakibe karşı, şans %25).

Konsol:
```
dotnet run -c Release --project KartOyunlari          (500 oyun)
dotnet run -c Release --project KartOyunlari -- 100   (100 oyun)
```
Turnuvalar, tek oyun izleme, MCTS'e karşı oynama ve 21 deneyleri menüden seçiliyor.

Testler:
```
dotnet test
```

Turnuva sonuçları `sonuclar/` klasörüne csv olarak yazılır (ayraç `;`, Excel'de direkt açılıyor).
Arayüzden çalıştırılan turnuvaların dosyaları `arayuz_` ile başlar.

## MCTS
- UCT, c = √2, hamle başına 1000 iterasyon
- Bilinmeyen kartlar (rakibin eli, kapalı kartlar, deste) görülen kartlarla çelişmeyecek şekilde
  rastgele dağıtılıyor (determinizasyon), yani MCTS rakibin kartlarını görmüyor
- Pişti ve Oh Hell'de 10 determinizasyon x 100 iterasyon, 21'de her iterasyonda yeni dağıtım
- Oh Hell'de renge uyamayan oyuncunun o rengi bitmiş sayılıyor, dağıtırken ona o renk verilmiyor
- Simülasyon rastgele, en çok ziyaret edilen hamle oynanıyor
