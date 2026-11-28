# 🐤 Flappy Bird — WinForms Edition

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![GDI+](https://img.shields.io/badge/GDI%2B-Çizim-FFB000?style=for-the-badge)

> Space'e bas, zıpla, borulara çarpma. Basit görünüyor, değil mi? 😏

Hiçbir oyun motoru kullanmadan, sadece bir **Timer**, birkaç **sınıf** ve biraz fizikle Flappy Bird'ü Windows Forms'ta yeniden yazdım. Oyun geliştirme geçmişimden gelen bir alışkanlıkla oyun mantığını çizimden tamamen ayırdım. YMH 219 Nesne Tabanlı Programlama dersi için geliştirdim.

![Oyun ekranı](screenshots/oyun.png)

## 🎮 Kontroller

| Tuş | Ne yapar? |
|:---:|---|
| `Space` / `↑` | Zıpla 🪽 |
| `R` | Game Over'dan sonra yeniden başla |
| `F2` | Yeni oyun (Oyun menüsü) |

## ✨ Neler var?

- ⏱️ **20 ms'lik Timer** ile akıcı oyun döngüsü
- 🌍 **Yer çekimi:** kuş her karede biraz daha hızlı düşüyor
- 🟩 **3 boru** sağdan sola akıyor; ekrandan çıkan boru rastgele boşlukla en sona geri dönüyor
- 💥 **Çarpışma kontrolü:** boruya, zemine ya da tavana değersen oyun biter
- 🏆 Geçtiğin her boru **+1 skor**, oturumdaki **en yüksek skor** da ekranda
- 🔁 Tek tuşla yeniden başlama
- 🎨 Titremesiz çizim (`DoubleBuffered`)

![Game Over](screenshots/game-over.png)

## 🧠 Oyun döngüsü

```mermaid
flowchart TD
    T["⏱️ Timer Tick (20 ms)"] --> K["Kuş: hız += yer çekimi, Y += hız"]
    K --> E[Borular sola kayar]
    E --> R{Boru ekrandan çıktı mı?}
    R -- Evet --> R2[En sağa taşı, yeni boşluk]
    R -- Hayır --> S
    R2 --> S{Boru geçildi mi?}
    S -- Evet --> S2[Skor +1]
    S -- Hayır --> C
    S2 --> C{Çarpışma var mı?}
    C -- Evet --> G["💀 GAME OVER, Timer durur"]
    C -- Hayır --> P[🎨 Invalidate → Paint]
    P --> T
```

## 🏗️ Sınıf yapısı

```mermaid
classDiagram
    class Kus {
        +float Y
        +float DikeyHiz
        +Zipla(guc)
        +Guncelle(yerCekimi)
        +Sinirlar() Rectangle
    }
    class Engel {
        +int X
        +int BoslukY
        +bool Gecildi
        +Hareket(hiz)
        +YenidenKonumla(x, boslukY)
        +UstBoru() Rectangle
        +AltBoru(zeminY) Rectangle
    }
    class Oyun {
        +int Skor
        +int EnYuksekSkor
        +int OyunHizi
        +float YerCekimi
        +bool OyunBitti
        +YeniOyun()
        +Zipla()
        +Guncelle()
    }
    Oyun *-- Kus
    Oyun *-- "3" Engel
    Form1 --> Oyun
```

`Oyun` sınıfı arayüzden habersiz, sadece kuralları biliyor. `Form1` ise yalnızca tuşları dinleyip ekrana çiziyor. Bu ayrım sayesinde oyun mantığı formu açmadan bile test edilebiliyor.

## 🚀 Çalıştır

```bash
git clone https://github.com/Nehirkktn/YMH219-FlappyBird.git
```

1. `FlappyBird/FlappyBird.csproj` dosyasını **Visual Studio 2022** ile aç
2. `F5`'e bas ve skor tablosunu zorla 🏁

## ⚠️ Bilinen sınırlamalar

- En yüksek skor dosyaya kaydedilmiyor, uygulama kapanınca sıfırlanıyor
- Hız sabit, seviye ilerledikçe zorlaşma henüz yok
- Kuş ve borular resim değil, basit şekiller (elips + dikdörtgen)

## 🤖 Geliştirme notu

Bu projeyi geliştirirken **Claude (yapay zekâ)** ile birlikte çalıştım; commit'lerde ortak yazar olarak görünmesinin sebebi bu.

## 👩‍💻 Geliştirici

**Nehir Kökten** · 250541039 · [@Nehirkktn](https://github.com/Nehirkktn)
Fırat Üniversitesi Teknoloji Fakültesi — Yazılım Mühendisliği
