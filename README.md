# YMH219-Translator

Windows Forms ile geliştirilmiş çok dilli sözlük ve çeviri uygulaması. Kullanıcının girdiği metni
MyMemory çeviri API'sine asenkron olarak gönderir ve dönen çeviriyi arayüzde gösterir.
Nesne Tabanlı Programlama (YMH219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler
- C# / .NET 10, Windows Forms
- `HttpClient` ile web API çağrısı
- `async` / `await` ile asenkron programlama
- `System.Text.Json` ile JSON çözümleme (ek NuGet paketi gerekmez)
- API: [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php). Anahtar gerektirmediği ve ücretsiz olduğu için tercih edildi; kaynak koda gömülü bir API anahtarı yoktur.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `https://github.com/ulkutuanna/YMH219-Translator.git`
2. Visual Studio 2026 ile klasördeki `.sln` dosyasını açın (.NET 10 SDK gerekir).
3. `F5` ile çalıştırın. Uygulama internet bağlantısı gerektirir.

## Temel Özellikler
- Kaynak ve hedef dil seçimi (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça)
- `⇄` butonuyla kaynak ve hedef dili tek tıkla yer değiştirme
- İstek sürerken arayüzü dondurmayan asenkron çeviri
- Boş metin, aynı dil seçimi, çok uzun metin, internet kesintisi, zaman aşımı ve servis hatalarında
  anlaşılır uyarı mesajı; uygulama hata sonrasında da çalışmaya devam eder
- Çeviri mantığı arayüzden ayrı `CeviriServisi` sınıfında kapsüllenmiştir

## Proje Yapısı
- `Models/Dil.cs`: dil adı ve dil kodunu tutan model sınıfı
- `Services/CeviriServisi.cs`: API isteğini gönderen ve JSON cevabını çözümleyen servis sınıfı
- `Form1.cs`: arayüz ve olay yöneticileri

## Ekran Görüntüleri
Başarılı çeviri:

![Başarılı çeviri](YMH219-Translator/screenshots/basarili-ceviri.png)

Aynı dil seçildiğinde girdi uyarısı:

![Girdi uyarısı](YMH219-Translator/screenshots/girdi-uyarisi.png)

Çevrimdışı durumda hata mesajı:

![Çevrimdışı hata](YMH219-Translator/screenshots/cevrimdisi-hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- İstek başına en fazla 500 karakter çevrilebilir (MyMemory sınırı)
- Anonim kullanımda günlük kota sınırı vardır; aşılırsa servis hata döndürür
- İnternet bağlantısı olmadan çalışmaz
- Çeviri kalitesi kullanılan API'ye bağlıdır
- Geliştirme fikirleri: çeviri geçmişini tutma ve dosyaya kaydetme, çevrilen metni sesli okutma

## Öğrenci
- Ad Soyad: Ülkü Tuanna Kara
- Öğrenci No: 250541077
