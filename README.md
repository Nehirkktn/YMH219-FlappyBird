# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

Windows Forms üzerinde Timer ve klavye olaylarıyla çalışan basit bir Flappy Bird oyunu. Kuş yer çekimiyle düşer, Space tuşuyla zıplar, borular sağdan sola akar.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (`Timer`, `KeyDown`, `Paint` / GDI+ çizim)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Nehirkktn/YMH219-FlappyBird.git`
2. `FlappyBird/FlappyBird.csproj` dosyasını Visual Studio 2022 ile açın.
3. `F5` ile çalıştırın.

## Kontroller

| Tuş | İşlev |
|---|---|
| `Space` / `↑` | Zıpla |
| `R` (Game Over'da) / `F2` | Yeni oyun |

## Temel Özellikler

- Timer (20 ms) ile oyun döngüsü
- Yer çekimi: her tick'te dikey hız artar, kuş aşağı düşer
- 3 engel sağdan sola hareket eder; ekrandan çıkan engel rastgele boşlukla sağa yeniden konumlanır
- Çarpışma kontrolü (`Rectangle.IntersectsWith`): boru, zemin veya tavana çarpınca oyun durur ve **GAME OVER** gösterilir
- Her geçilen engelde skor +1, oturum boyunca en yüksek skor
- Oyun > Yeni Oyun ile yeniden başlatma

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `Kus` | Konum, dikey hız, `Zipla()`, yer çekimiyle `Guncelle()` |
| `Engel` | Üst/alt boru, boşluk konumu, `Hareket()`, `YenidenKonumla()` |
| `Oyun` | Skor, hız, yer çekimi, oyun durumu; engelleri ve çarpışmayı yönetir |
| `Form1` | Timer, klavye olayları ve çizim |

## Ekran Görüntüleri

![Oyun ekranı](screenshots/oyun.png)

![Game Over](screenshots/game-over.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- En yüksek skor dosyaya kaydedilmez, uygulama kapanınca sıfırlanır.
- Oyun hızı sabittir, seviye arttıkça hızlanma yoktur.
- Görseller resim yerine basit şekillerle (elips/dikdörtgen) çizilmiştir.

## Öğrenci

- **Ad Soyad:** Nehir Kökten
- **Öğrenci No:** 250541039
