# YMH219_Translator — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

## 1. Proje Adı ve Kısa Açıklama
**YMH219_Translator**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# Windows Forms ile geliştirilmiş asenkron çok dilli sözlük ve çeviri uygulamasıdır.

## 2. Kullanılan Teknolojiler ve API Seçimi
- **Dil ve Ortam:** C# / .NET 8.0 (`net8.0-windows`) — Windows Forms
- **Ağ ve JSON:** `System.Net.Http.HttpClient` ve `System.Text.Json.JsonDocument`
- **API Tercihi:** Ücretsiz ve anahtarsız (`keyless`) **MyMemory Translation REST API** (`api.mymemory.translated.net/get`) kullanılmıştır.

## 3. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirip çıkarın.
2. **Visual Studio 2022 / 2026** ile `YMH219_Translator.csproj` dosyasını açıp **F5** tuşuna basın (veya terminalde `dotnet run` çalıştırın).
3. Kaynak ve hedef dili seçip metninizi yazın (veya **Hazır Kalıp** listesinden seçin) ve **Metni Çevir** butonuna tıklayın.

## 4. Uygulamanın Temel Özellikleri
- **Servis Katmanı:** API bağlantısı, URL kodlama, JSON çözümleme ve hata kontrolleri `Services/SozlukApiServisi.cs` sınıfında kapsüllenmiştir.
- **Asenkron İstek (`async/await`):** Çeviri süresince arayüz donmaz, durum çubuğunda bilgilendirme gösterilir.
- **Hazır Kalıplar ve Geçmiş:** Hazır örnek cümle listesi, dil yönü değiştirme (`⇄`), çeviri geçmişi tablosu ve `.txt` olarak kaydetme özellikleri bulunur.
- **Hata Yönetimi:** Boş girdi, aynı dil seçimi, 500 bayt sınırı ve çevrimdışı internet kesintilerinde uygulama kapanmadan uyarı mesajı verir.

## 5. Ekran Görüntüleri
### Başarılı Çeviri ve Geçmiş Kaydı
![Başarılı Çeviri](ekran1.png)

### Farklı Dil Çifti ve Hazır Kalıp Kullanımı
![Farklı Dil Çifti](ekran2.png)

### Çevrimdışı Durumda Ağ Hatası Yönetimi
![Ağ Hatası Yönetimi](ekran3.png)

## 6. Bilinen Sınırlamalar ve Geliştirme Notları
- Canlı çeviri için internet bağlantısı gerekir; çevrimdışı durumda uygulama çökmeden kullanıcıyı uyarır.
- Ücretsiz MyMemory API tek seferde en fazla **500 bayt** UTF-8 metin kabul etmektedir.

## 7. Öğrenci Bilgileri
- **Ad Soyad:** Sabiha Nur Çay
- **Öğrenci No:** 250541076
