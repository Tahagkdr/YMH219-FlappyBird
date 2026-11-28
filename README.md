# YMH219-FlappyBird

Zamanlayıcı ve klavye olaylarıyla çalışan, Flappy Bird benzeri bir Windows Forms oyunudur.

## Kullanılan Teknolojiler

- C# / .NET (Windows Forms)
- GDI+ (System.Drawing) ile çizim
- Timer ile oyun döngüsü
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Tahagkdr/YMH219-FlappyBird.git`
2. `FlappyBird` klasöründeki çözüm dosyasını Visual Studio ile açın.
3. `F5` tuşuna basın.

## Nasıl Oynanır

- **Boşluk** veya **Yukarı Ok**: zıplama
- **R** veya **YENİ OYUN**: oyun bitince yeniden başlatma

## Temel Özellikler

- Yer çekimi ve zıplama
- Sağdan sola hareket eden, yeniden konumlandırılan engeller
- Engel ve zemin çarpışma kontrolü, Game Over ekranı
- Skor sayacı ve skor arttıkça artan hız
- Nesne tabanlı yapı (`Kus`, `Engel`, `Oyun` sınıfları)

## Ekran Görüntüleri

![Oyun ekranı](ekran1.png)

![Game Over](ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- En yüksek skor saklanmaz.
- Ses efekti ve zorluk seçimi yoktur.
- Pencere boyutu sabittir.

## Öğrenci

- **Ad Soyad:** Muhammed Taha Gökdere
- **Öğrenci Numarası:** 250541092