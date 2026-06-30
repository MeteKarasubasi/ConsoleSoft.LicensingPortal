# Licensing Portal UI ve Operasyon Tamamlama Roadmap'i

> Amaç: Azure Portal benzeri Türkçe, operasyon odaklı bir arayüzle ürün lisansları, lisans politikaları, müşteriler, kurulumlar ve cihazları eksiksiz yönetilebilir hale getirmek.

## Durum Özeti

- Azure SQL veritabanı oluşturuldu, migration'lar uygulandı ve admin seed işlemi tamamlandı.
- Admin panel, müşteri portalı ve public lisans API uçları mevcut.
- Mevcut sayfalar işlevsel iskelete sahip, ancak görsel tema temel Bootstrap seviyesinde.
- Bazı yönetim sayfalarında İngilizce metinler kalmış durumda.
- Ana `/` sayfası ürün paneline uygun değil.
- Private key daha önce test sürecinde üretildi; gerçek kullanım öncesi yeni key ile değiştirilmesi gerekiyor.

## Tema Hedefi

- Üstte mavi ürün barı, solda kalıcı yönetim navigasyonu, içerikte yoğun ama okunabilir iş ekranları.
- Tüm arayüz Türkçe olacak.
- Kartlar yalnızca metrik, liste öğesi ve gerçek panel gerektiren alanlarda kullanılacak.
- Tablo, form, detay ve aksiyon sayfaları aynı spacing, renk, tipografi ve buton sistemiyle çalışacak.
- Müşteri portalı ve admin portalı aynı tasarım dilini paylaşacak, fakat ayrı bilgi mimarisi kullanacak.

## Sprint A - Güvenlik ve Anahtar Rotasyonu

- [x] Yeni RSA lisans anahtarı üret.
- [x] `Licensing:PrivateKeyPem` değerini User Secrets içinde yeni private key ile güncelle.
- [ ] Public key'i ürün kayıtları ve GlassSoft client tarafı için kontrollü şekilde yayınla. Geçici public key dosyası: `/tmp/licensing-public-key.pem`.
- [ ] Production'a çıkmadan önce testte görünen eski key'i iptal edilmiş kabul et.

## Sprint B - Navigation ve Shell

- [x] Admin layout'u Azure Portal benzeri üst bar + sol menü yapısına taşı.
- [x] Portal layout'u aynı tasarım diline taşı.
- [x] Ana `/` sayfasını login/portal yönlendirme ekranına dönüştür.
- [x] Mobilde menülerin erişilebilir kalmasını sağla.
- [x] Aktif menü göstergesi, bölüm başlıkları ve hızlı aksiyonları ekle.

## Sprint C - Türkçeleştirme ve UI Tutarlılığı

- [x] API Key ekranlarını Türkçeleştir.
- [x] Rol yönetimi ekranlarını Türkçeleştir.
- [x] Webhook abonelik ekranlarını Türkçeleştir.
- [x] Genel tablo, form, detay ve buton görünümlerini tek CSS sistemiyle hizala.
- [x] Login ekranlarını ürün temasına uygun hale getir.
- [x] Login formlarında sabit action + anti-forgery token kullanımı doğrulandı.
- [x] Portal login ekranında admin cookie varken görünen yanlış kullanıcı/çıkış durumu giderildi.

## Sprint D - Lisans Operasyon Akışı

- [x] Ürün, müşteri, kurulum, lisans, cihaz ve API key menüleri tek admin navigasyonunda toplandı.
- [x] Lisans oluşturma iki adımlı akışı korunuyor.
- [x] API Key üretimi panelden tek sefer gösterilecek şekilde çalışıyor.
- [x] Cihaz limiti ve fingerprint bazlı aktivasyon mevcut servis üzerinden korunuyor.
- [x] Admin seed mevcut admin kullanıcısını secret'taki şifre ve Admin rolüyle senkronlayacak hale getirildi.
- [ ] GlassSoft repo/client tarafında public key ve aktivasyon ekranı entegrasyonu yapılacak.

## Sprint E - Doğrulama

- [x] `dotnet build ConsoleSoft.LicensingPortal.slnx`
- [x] `dotnet test ConsoleSoft.LicensingPortal.slnx --no-build`
- [x] Azure SQL üzerinde pending migration kontrolü
- [x] Lokal uygulama açılış kontrolü
- [x] Admin login ekranı görsel kontrolü
- [x] Admin dashboard ve ana CRUD sayfaları görsel kontrolü
- [x] Müşteri portalı temel ekranları görsel kontrolü
- [ ] API aktivasyon akışı için canlı test lisansı ile uçtan uca doğrulama

## Tamamlanmış Kabul Kriterleri

- Uygulama localde açılır ve admin login sayfası Türkçe tema ile görünür.
- Admin panelde Dashboard, Müşteriler, Kurulumlar, Lisanslar, Ürünler, Politikalar, Modüller, Cihazlar, Raporlar, API Anahtarları, Roller ve Webhook menüleri erişilebilir.
- Müşteri portalında Lisanslarım, Cihazlarım, Geçmişim ve Yenileme Taleplerim erişilebilir.
- Azure SQL migration durumu temizdir.
- Build ve testler geçer.
- Yeni private key secret olarak saklanır; `.env` veya appsettings içine secret yazılmaz.
