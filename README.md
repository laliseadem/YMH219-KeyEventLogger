# YMH219-KeyEventLogger — Eğitsel Klavye Olay İzleyici

## Proje Açıklaması
Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş eğitsel bir Windows Forms uygulamasıdır. Uygulama, klavye olaylarının (`KeyDown` ve `KeyUp`) olay güdümlü (event-driven) ve nesne tabanlı bir mimariyle nasıl yakalandığını, zaman damgasıyla biçimlendirildiğini ve yerel `.txt` dosyalarına nasıl aktarıldığını göstermektedir.

> **Güvenlik ve Kapsam Sınırı:** Bu uygulama bir sistem keylogger'ı değildir. Global klavye kancası (hook) içermez, arka planda çalışmaz ve ağ iletişimi yapmaz. Yalnızca uygulama penceresi aktif (odakta) iken gerçekleşen tuş basımlarını yakalar.

## Kullanılan Teknolojiler
- **Dil:** C#
- **Çatı (Framework):** .NET 10.0 (`net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Geliştirme Ortamı:** Visual Studio Code

## Kurulum ve Çalıştırma Adımları
1. Bilgisayarınızda **.NET 10.0 SDK** yüklü olduğundan emin olun.
2. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/](https://github.com/)<laliseadem>/YMH219-KeyEventLogger.git
   cd YMH219-KeyEventLogger


   ## Ekran Görüntüleri ve Örnek Çıktı

### 1. Uygulama Arayüzü ve Canlı Tuş Yakalama
![Kayıt Aktif Ekran Görüntüsü](demo/screenshot1.png)

### 2. Kayıt Durduruldu ve İstatistik Görünümü
![Kayıt Durduruldu Ekran Görüntüsü](demo/screenshot2.png)

### Örnek Kayıt Dosyası (.TXT)
Uygulama tarafından dışa aktarılan örnek log dosyasını incelemek için:
- 📄 [Örnek KeyLog Çıktısını Görüntüle (sample_keylog.txt)](demo/sample_keylog.txt)

## Öğrenci
**Ad Soyad:** _Lalise Adem Wado_  
**Öğrenci No:** _240541610_
