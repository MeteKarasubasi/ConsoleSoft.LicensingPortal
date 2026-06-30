# ConsoleSoft.LicensingPortal — Geliştirme Roadmap'i

> **Merkezi Lisans Yönetim Paneli** — Tüm ürünler (GlassSoft, X, Y, Z) için lisans üretimi, aktivasyonu, takibi ve yönetimi.

**Başlangıç:** 27 Haziran 2026  
**Durum:** LicensingPortal tarafı derleniyor ve testleri geçiyor; production kullanımı için konfigürasyon/deploy adımları ve GlassSoft repo entegrasyonu tamamlanmalı.

---

## 1. Proje Özeti

ConsoleSoft.LicensingPortal, ConsoleSoft'un tüm yazılım ürünleri için merkezi lisans yönetim sistemidir. Ayrı bir repository'de geliştirilir, GlassSoft ve diğer ürünler API üzerinden bu sistemle konuşur.

### Temel Kararlar

| Karar | Seçim | Gerekçe |
|-------|-------|---------|
| Repository | Ayrı repo (`ConsoleSoft.LicensingPortal`) | Ürünlerden bağımsız ölçekleme |
| Teknoloji | .NET 10, EF Core 10, SQL Server, ASP.NET Core MVC + Web API | GlassSoft ile aynı ekosistem |
| Secret yönetimi | .NET User Secrets, server/app secret settings veya CI/CD secret store | `.env`/appsettings içinde production secret yok |
| Private key saklama | Secret store (`Licensing:PrivateKeyPem`) | Private key sadece sunucuda, public key ürün/client tarafında |
| Lisans modeli | Hibrit: Lisans Key (online aktivasyon) → Lisans Dosyası (offline çalışma) | Cihaz kontrolü + offline kullanım |
| Cihaz kontrolü | İlk aktivasyon online, sonra offline. `maxMachines` sunucuda sayılır | 11. cihaz aktivasyonda engellenir |
| Offline-first | Evet, ilk aktivasyon hariç | Cam atölyeleri internet kesintisi |
| Self-service portal | Evet | Müşteri kendi lisans/cihaz yönetimi |
| Ödeme entegrasyonu | Yok | Manuel satış |
| Lisans süreleri | 1/2/3/4/5 yıllık policy'ler | Yıllık lisanslama modeli |
| Multi-product | GlassSoft + gelecekte X, Y, Z ürünler (sekmeli) | Tek panelden tüm ürünler |

---

## 2. Mimari

### 2.1 Proje Yapısı

```
ConsoleSoft.LicensingPortal/
├── docs/
│   ├── architecture.md
│   ├── api-contract.md
│   └── deployment.md
├── src/
│   ├── LicensingPortal.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Interfaces/
│   │   └── ValueObjects/
│   ├── LicensingPortal.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   └── Validators/
│   ├── LicensingPortal.Infrastructure/
│   │   ├── Data/
│   │   ├── Identity/
│   │   ├── Licensing/
│   │   ├── Email/
│   │   ├── Security/
│   │   └── Migrations/
│   └── LicensingPortal.Web/
│       ├── Controllers/        # MVC panel
│       ├── Api/                # Web API controllers
│       ├── Views/
│       ├── wwwroot/
│       └── Program.cs
├── tests/
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   └── Integration.Tests/
├── tools/
│   └── LicensingPortal.Cli/   # CLI ile lisans üretimi
└── ConsoleSoft.LicensingPortal.slnx
```

### 2.2 Teknoloji Yığını

- **Runtime:** .NET 10
- **Web:** ASP.NET Core MVC + Web API
- **ORM:** EF Core 10
- **Veritabanı:** SQL Server
- **Kimlik doğrulama:** ASP.NET Core Identity (panel), API Key ( ürün entegrasyonu)
- **Kriptografi:** RSA-3072/SHA-256 (GlassSoft ile uyumlu)
- **UI:** ASP.NET Core MVC + Bootstrap

---

## 3. Veri Modeli

### 3.1 Entity Listesi

| Entity | Açıklama |
|--------|----------|
| `Product` | Yazılım ürünü (GlassSoft, XProduct, ...) |
| `LicensePolicy` | Ürün için lisans planı (1Y/2Y/3Y/4Y/5Y) |
| `Feature` | Ürün modülü/özelliği (Customers, Sales, ...) |
| `Customer` | Müşteri firma |
| `CustomerContact` | Müşteri yetkilisi |
| `Installation` | Bir ürün kurulumu |
| `License` | Müşteri/kurulum için üretilmiş lisans |
| `Machine` | Aktive edilmiş cihaz |
| `LicenseHistory` | Lisans geçmişi (immutable) |
| `ActivationLog` | Aktivasyon/check-in logları |
| `ApiKey` | API erişim anahtarı |
| `PortalUser` | Panel kullanıcısı (ConsoleSoft çalışanı) |
| `CustomerUser` | Self-service portal kullanıcısı (müşteri) |
| `RenewalRequest` | Yenileme talebi |

### 3.2 Temel İlişkiler

```
Product (1) ─── (N) LicensePolicy
Product (1) ─── (N) Feature
Customer (1) ─── (N) Installation
Installation (1) ─── (N) License
License (1) ─── (N) Machine
License (1) ─── (N) LicenseHistory
License (1) ─── (N) ActivationLog
Customer (1) ─── (N) CustomerUser
```

---

## 4. Lisans Akışı (Hibrit Aktivasyon)

### 4.1 Lisans Üretimi (Panel)

```
1. Admin panelden müşteri oluşturur
2. Admin kurulum oluşturur → InstallationId (GUID) üretilir
3. Admin lisans oluşturur:
   - Ürün seçilir (GlassSoft)
   - Müşteri seçilir
   - Kurulum seçilir
   - Politika seçilir (1Y/2Y/3Y/4Y/5Y)
   - maxUsers girilir (örn. 20)
   - maxMachines girilir (örn. 7)
   - modules seçilir
4. LicenseKey üretilir: GS-2026-001-ABCD
5. Müşteriye sadece LicenseKey + InstallationId iletilir
6. Cihaza bağlı `license.json`, ilk online aktivasyonda sunucu tarafından üretilir
```

### 4.2 Cihaz Aktivasyonu (İlk Sefer — Online)

```
1. GlassSoft açılır → license.json yok → Lisans Key ekranı
2. Kullanıcı key girer → "Aktive Et"
3. GlassSoft cihaz fingerprint'ini hesaplar (CPU + Disk + MAC → SHA256)
4. Sunucuya aktivasyon isteği:
   POST /api/v1/licenses/activate
   { licenseKey, installationId, machineFingerprint, machineName }
5. Sunucu kontrolleri:
   ✓ Key geçerli mi?
   ✓ Süre dolmamış mı?
   ✓ maxMachines aşılmadı mı?
   ✓ Bu cihaz zaten kayıtlı mı?
6. Başarılı:
   → Machine kaydı oluştur
   → Cihaza özel license.json üret (fingerprint gömülü, RSA imzalı)
   → license.json döndür
7. GlassSoft license.json'ı App_Data/'a kaydeder → Login ekranına yönlendirir

Başarısız:
   → Hata mesajı gösterilir
   → Key ekranında kalır
```

### 4.3 Offline Çalışma (Aktivasyondan Sonra)

```
1. GlassSoft açılır → license.json var
2. Cihaz fingerprint'ini hesaplar
3. license.json içindeki fingerprint ile karşılaştırır
   - Eşleşmiyor → lisans geçersiz (kopyalanmış dosya) → Key ekranına yönlendir
   - Eşleşiyor → RSA imzasını doğrula
4. İmza geçerli → Login ekranına geç
5. İnternet GEREKMEZ
```

### 4.4 Yenileme

```
1. Sistem 30/15/7/1 gün önce hatırlatma gönderir
2. Admin panelden "Yenile" → yeni süre → yeni LicenseKey
3. Müşteri GlassSoft'ta "Lisansı Yenile" → yeni key girer
4. Online aktivasyon → yeni license.json
5. Eski cihazlar korundur (machine kayıtları taşınır)
```

### 4.5 Cihaz Yönetimi

```
- maxMachines=7 lisans → 7 cihaz aktivasyonda kaydedilir
- 8. cihaz aktivasyon reddedilir
- Self-service portal'dan cihaz deaktive edilip yeri açılır
- Admin panelden cihaz silinebilir
```

### 4.6 Güvenlik Özeti

| Saldırı Girişimi | Sonuç |
|------------------|-------|
| 11. cihaz aktivasyona çalışır | Sunucu reddeder (limit dolu) |
| Cihaz 1'in license.json'ını Cihaz 11'e kopyalar | Fingerprint uyuşmaz, GlassSoft reddeder |
| License.json dosyasını düzenler | RSA imzası bozulur, doğrulama başarısız |
| License.json'da maxMachines=100 yapar | RSA imzası bozulur |
| Aktivasyondan sonra interneti keser | Sorun yok, offline çalışır |

---

## 5. API Contract

### 5.1 Public API (GlassSoft ERP'nin çağırdığı)

| Endpoint | Method | Açıklama |
|----------|--------|----------|
| `/api/v1/licenses/activate` | POST | Lisans key ile cihaz aktivasyonu |
| `/api/v1/licenses/validate` | POST | Lisans doğrulama (online) |

**Auth:** `Authorization: ApiKey <key>`

**Activate Request:**
```json
{
  "licenseKey": "GS-2026-001-ABCD",
  "installationId": "abc123def456...",
  "machineFingerprint": "a1b2c3d4e5f6...",
  "machineName": "ATOLYE-PC"
}
```

**Activate Response (başarılı):**
```json
{
  "isValid": true,
  "status": "Active",
  "licenseFile": "{ ... imzalı JSON ... }",
  "expiresAtUtc": "2027-06-27T23:59:59Z",
  "maxUsers": 20,
  "maxMachines": 7,
  "modules": ["Customers", "Sales", "Inventory"],
  "message": "Aktivasyon başarılı."
}
```

**Activate Response (reddedildi):**
```json
{
  "isValid": false,
  "status": "Rejected",
  "licenseFile": null,
  "message": "Cihaz limiti dolu (7/7). Yeni cihaz eklemek için mevcut cihazlardan birini deaktive edin."
}
```

### 5.2 Admin Panel Route'ları

Admin tarafı ayrı JSON API olarak değil, cookie authentication kullanan MVC Area olarak uygulanmıştır. Bu nedenle `/api/v1/products`, `/api/v1/customers` gibi endpoint'ler mevcut değildir; yönetim işlemleri aşağıdaki route ailesi üzerinden yapılır.

| Route | Açıklama |
|-------|----------|
| `/Admin/Dashboard` | KPI'lar, yaklaşan expiration'lar, son aktivasyonlar |
| `/Admin/Products` | Ürün CRUD, ürün anahtar bilgileri |
| `/Admin/Features` | Ürün modülleri CRUD |
| `/Admin/LicensePolicies` | Ürün politikaları CRUD |
| `/Admin/Customers` | Müşteri CRUD ve detay |
| `/Admin/Installations` | Kurulum CRUD ve detay |
| `/Admin/Licenses` | Lisans listeleme, oluşturma, yenileme, iptal/askıya alma |
| `/Admin/Machines` | Cihaz listeleme ve deaktive etme |
| `/Admin/Reports` | Süresi dolan/yaklaşan ve ürün bazlı raporlar |
| `/Admin/AuditLogs` | Audit log |
| `/Admin/ApiKeys` | API key üretme/iptal |
| `/Admin/Roles` | Rol ve kullanıcı rol yönetimi |
| `/Admin/WebhookSubscriptions` | Webhook abonelikleri |

### 5.3 Self-Service Portal Route'ları

Müşteri portalı da ayrı JSON API olarak değil, cookie authentication kullanan MVC Area olarak uygulanmıştır.

| Route | Açıklama |
|-------|----------|
| `/Portal/Account/Login` | Müşteri girişi |
| `/Portal/Account/Register` | Lisans key ile müşteri kullanıcı kaydı |
| `/Portal/Account/ForgotPassword` | Şifre sıfırlama talebi |
| `/Portal/Licenses` | Lisanslarım |
| `/Portal/Licenses/Details/{id}` | Lisans detay |
| `/Portal/Licenses/History` | Lisans ve aktivasyon geçmişi |
| `/Portal/Machines` | Cihazlarım ve cihaz deaktive etme |
| `/Portal/RenewalRequests` | Yenileme talepleri |

---

## 6. Panel Ekranları

### 6.1 Admin Panel (ConsoleSoft çalışanları)

| Ekran | İçerik |
|-------|--------|
| Dashboard | Aktif lisans sayısı, müşteri sayısı, ürün dağılımı, yaklaşan expiration'lar, son aktivasyonlar |
| Ürünler (sekmeli) | Her ürün için sekme: ürün bilgisi, policy'ler, modüller, API key'ler |
| Politikalar | 1Y/2Y/3Y/4Y/5Y policy yönetimi |
| Modüller | Ürün başına modül listesi (Customers, Sales, Inventory, ...) |
| Müşteriler | CRUD + detay (kurulumlar, lisanslar, notlar) |
| Kurulumlar | Liste + detay (InstallationId, fingerprint, aktif lisans) |
| Lisanslar | Liste (filtreli) + oluşturma sihirbazı + detay (cihazlar, geçmiş, yenileme, iptal) |
| Cihazlar | Tüm kayıtlı cihazlar, lisans bazlı, deaktive etme |
| Raporlar | Süresi dolanlar, yaklaşanlar, ürün bazlı, müşteri bazlı |
| Audit Log | Tüm işlemler, filtrelenebilir |
| Ayarlar | E-posta, API key'ler, roller, bildirim şablonları |

### 6.2 Self-Service Portal (Müşteriler)

| Ekran | İçerik |
|-------|--------|
| Giriş | E-posta + şifre |
| Lisanslarım | Aktif lisanslar, durum, bitiş tarihi, geri sayım |
| Lisans Detay | Modüller, kullanıcı limiti, cihaz limiti |
| Cihazlarım | Aktif cihazlar, deaktive etme |
| Yenileme Talebi | 1-5 yıl seçimi, talep gönderme |
| Geçmiş | Aktivasyon ve yenileme geçmişi |

---

## 7. GlassSoft ERP Değişiklikleri

GlassSoft repo'sunda yapılacak değişiklikler (Sprint 6):

| Bileşen | Değişiklik |
|---------|------------|
| `appsettings.json` | `License:ServerUrl`, `License:ApiKey` ekle |
| `LicenseOptions` | `ServerUrl`, `ApiKey`, `LicenseKey` alanları ekle |
| `LicensePayload` | `product`, `version`, `environment`, `machineFingerprint` alanları ekle |
| `FileLicenseService` | `ActivateAsync(key)` metodu ekle (online aktivasyon) |
| `LicenseMiddleware` | license.json yoksa lisans key ekranına yönlendir |
| **Yeni:** `LicenseActivationController` | Lisans key giriş ekranı, aktivasyon |
| **Yeni:** `LicenseActivationView` | Key giriş formu, aktivasyon butonu |
| **Yeni:** `MachineFingerprintService` | Cihaz parmak izi üretimi (CPU, disk, MAC) |
| `LicenseController` | Geliştirilmiş UI (geri sayım, modüller, cihaz listesi) |
| `UsersController` | `maxUsers` kontrolü korunur |

---

## 8. Sprint Planı

### Sprint 0: Proje Kurulumu (3-5 gün) ✅ Tamamlandı

- [x] S0.1 — Git reposu oluştur (`git init`, `.gitignore`, `README.md`)
- [x] S0.2 — Solution dosyası oluştur (`ConsoleSoft.LicensingPortal.slnx`)
- [x] S0.3 — Domain projesi oluştur (`LicensingPortal.Domain`)
- [x] S0.4 — Application projesi oluştur (`LicensingPortal.Application`)
- [x] S0.5 — Infrastructure projesi oluştur (`LicensingPortal.Infrastructure`)
- [x] S0.6 — Web projesi oluştur (`LicensingPortal.Web`)
- [x] S0.7 — Test projeleri oluştur (`Domain.Tests`, `Application.Tests`, `Integration.Tests`)
- [x] S0.8 — Proje referanslarını bağla (Dependency graph)
- [x] S0.9 — NuGet paketlerini ekle (EF Core, Identity, SqlServer)
- [x] S0.10 — `dotnet build` ile solution derlemeyi doğrula (0 hata, 0 uyarı)
- [x] S0.11 — `.gitignore` ve `README.md` ekle
- [x] S0.12 — İlk commit

**Doğrulama:** ✅ `dotnet build` başarılı (0 uyarı, 0 hata), 7 proje derlendi.

---

### Sprint 1: Domain ve Veritabanı (5-7 gün) ✅ Tamamlandı

- [x] S1.1 — Enum'ları oluştur (`LicenseType`, `LicenseStatus`, `LicenseAction`, `PortalUserRole`)
- [x] S1.2 — `Product` entity'si
- [x] S1.3 — `LicensePolicy` entity'si
- [x] S1.4 — `Feature` entity'si
- [x] S1.5 — `Customer` ve `CustomerContact` entity'leri
- [x] S1.6 — `Installation` entity'si
- [x] S1.7 — `License` entity'si
- [x] S1.8 — `Machine` entity'si
- [x] S1.9 — `LicenseHistory` entity'si
- [x] S1.10 — `ActivationLog` entity'si
- [x] S1.11 — `ApiKey` entity'si
- [x] S1.12 — `PortalUser` entity'si
- [x] S1.13 — `CustomerUser` entity'si
- [x] S1.14 — `RenewalRequest` entity'si
- [x] S1.15 — `BaseEntity` (Id, CreatedAt, UpdatedAt, IsDeleted)
- [x] S1.16 — `ApplicationDbContext` oluştur
- [x] S1.17 — Entity konfigürasyonları (OnModelCreating)
- [x] S1.18 — İlk migration oluştur (`InitialCreate`)
- [x] S1.19 — Seed data (GlassSoft ürünü, 5 policy, 8 modül) ✅ Admin kullanıcı Sprint 3'te eklenecek
- [x] S1.20 — `dotnet build` başarılı (0 hata, 0 uyarı)

**Doğrulama:** ✅ Migration oluşturuldu, seed data eklendi, build başarılı.

---

### Sprint 2: Lisans Çekirdeği (7-10 gün) ✅ Tamamlandı

- [x] S2.1 — `ILicenseGeneratorService` arayüzü
- [x] S2.2 — `LicenseGeneratorService` (RSA imzalı license.json üretimi)
- [x] S2.3 — `ILicenseValidatorService` arayüzü
- [x] S2.4 — `LicenseValidatorService` (offline doğrulama)
- [x] S2.5 — `IMachineFingerprintService` arayüzü
- [x] S2.6 — `MachineFingerprintService` (CPU + Disk + MAC → SHA256)
- [x] S2.7 — License key formatı: `{PRODUCT}-{YEAR}-{SEQ}-{CHECKSUM}`
- [x] S2.8 — `POST /api/v1/licenses/activate` endpoint
- [x] S2.9 — `POST /api/v1/licenses/validate` endpoint
- [x] S2.10 — API Key authentication middleware
- [x] S2.11 — Unit testler (generator, validator, fingerprint)
- [x] S2.12 — Aktivasyon akışı integration testi

**Doğrulama:** ✅ License üretilebilir, imzalanabilir, doğrulanabilir. Aktivasyon endpoint'i çalışır. Güncel doğrulama: `dotnet build` 0 hata/0 uyarı; `dotnet test --no-build` Domain 1, Application 10, Integration 8 test başarılı.

---

### Sprint 3: Admin Panel — Temel (10-14 gün) ✅ Tamamlandı

- [x] S3.1 — Identity kurulumu (login, logout, roller)
- [x] S3.2 — Layout + sidebar (ürün sekmeli)
- [x] S3.3 — Dashboard (KPI kartları)
- [x] S3.4 — Müşteri listesi sayfası
- [x] S3.5 — Müşteri oluşturma/düzenleme
- [x] S3.6 — Müşteri detay sayfası
- [x] S3.7 — Kurulum listesi sayfası
- [x] S3.8 — Kurulum oluşturma/düzenleme
- [x] S3.9 — Kurulum detay sayfası
- [x] S3.10 — Lisans listesi sayfası (filtreleme, sayfalama)
- [x] S3.11 — Lisans oluşturma sihirbazı (adım adım)
- [x] S3.12 — Lisans detay sayfası
- [x] S3.13 — Ürün listesi ve sekmeler
- [x] S3.14 — `dotnet build` ve UI doğrula

**Doğrulama:** ✅ Panelde müşteri, kurulum, lisans oluşturulabilir ve görüntülenebilir. Güncel doğrulama: `dotnet build` 0 hata/0 uyarı; `dotnet test --no-build` toplam 19 test başarılı.

---

### Sprint 4: Admin Panel — İleri (7-10 gün) ✅ Tamamlandı

- [x] S4.1 — Politika yönetimi (1Y-5Y CRUD)
- [x] S4.2 — Modül/özellik yönetimi CRUD
- [x] S4.3 — Lisans yenileme akışı
- [x] S4.4 — Lisans iptal/askıya alma
- [x] S4.5 — Cihaz yönetimi sayfası (deaktive etme)
- [x] S4.6 — Raporlar: Süresi dolanlar
- [x] S4.7 — Raporlar: Süresi yaklaşanlar (30/15/7 gün)
- [x] S4.8 — Raporlar: Ürün bazlı lisans dağılımı
- [x] S4.9 — Audit log sayfası
- [x] S4.10 — E-posta bildirim şablonları
- [x] S4.11 — Bildirim gönderim servisi (background)

**Doğrulama:** ✅ Tüm CRUD işlemleri çalışır, raporlar doğru veri gösterir. Tüm testler geçiyor.

---

### Sprint 5: Self-Service Portal (7-10 gün) ✅ Tamamlandı

- [x] S5.1 — Müşteri login ekranı
- [x] S5.2 — Portal layout (müşteri tarafı)
- [x] S5.3 — Lisanslarım sayfası (geri sayım, durum)
- [x] S5.4 — Lisans detay sayfası (modüller, limitler)
- [x] S5.5 — Cihazlarım listesi
- [x] S5.6 — Cihaz deaktive etme
- [x] S5.7 — Yenileme talebi formu
- [x] S5.8 — Geçmiş sayfası
- [x] S5.9 — CustomerUser kayıt ve şifre sıfırlama

**Doğrulama:** ✅ Müşteri giriş yapar, lisanslarını görür, cihaz yönetir, yenileme talebi gönderir. Tüm testler geçiyor.

---

### Sprint 6: GlassSoft Entegrasyonu (7-10 gün) ⚠️ Kısmen Tamamlandı

Bu repository, GlassSoft'un çağıracağı aktivasyon/doğrulama API'sini ve lisans dosyası üretimini sağlar. GlassSoft repo'sundaki client/middleware/UI değişiklikleri bu repo içinde doğrulanamaz; ayrı GlassSoft repository'sinde uygulanıp test edilmelidir.

- [ ] S6.1 — GlassSoft'ta `MachineFingerprintService` oluştur
- [ ] S6.2 — GlassSoft'ta `LicenseActivationController` + View (key ekranı)
- [ ] S6.3 — `FileLicenseService.ActivateAsync` (online aktivasyon)
- [ ] S6.4 — `LicenseMiddleware` güncelleme (key ekranına yönlendirme)
- [ ] S6.5 — `LicensePayload` v2 (yeni alanlar)
- [ ] S6.6 — `LicenseController` UI güncelleme (geri sayım, modüller, cihaz listesi)
- [ ] S6.7 — GlassSoft `appsettings.json` güncelleme (`License:ServerUrl`, `License:ApiKey`)
- [ ] S6.8 — GlassSoft `UsersController` maxUsers kontrolünün yeni payload ile doğrulanması
- [x] S6.9 — LicensingPortal tarafında aktivasyon API'si ve offline license payload üretimi test edildi
- [x] S6.10 — 11. cihaz reddi LicensingPortal integration testleri ile doğrulandı

**Doğrulama:** ⚠️ LicensingPortal tarafı hazır ve testleri geçiyor. GlassSoft client entegrasyonu ayrı repoda tamamlanmadan uçtan uca ürün aktivasyonu tamamlanmış sayılmamalı.

---

### Sprint 7: Hardening ve Operasyon (5-7 gün) ✅ Tamamlandı

- [x] S7.1 — API rate limiting
- [x] S7.2 — API key yönetimi sayfası
- [x] S7.3 — Rol/yetki yönetimi sayfası
- [x] S7.4 — Webhook dispatch altyapısı (opsiyonel)
- [x] S7.5 — CLI aracı (toplu lisans üretimi)
- [x] S7.6 — API dokümantasyonu
- [x] S7.7 — Deployment dokümantasyonu
- [x] S7.8 — E2E testler

**Doğrulama:** ✅ Operasyonel altyapı, dokümantasyon ve E2E testler mevcut. Canlı kullanım için Bölüm 11'deki production konfigürasyon adımları tamamlanmalı. Tüm testler geçiyor (Domain 1, Application 10, Integration 8).

---

### Sprint 8+: Yeni Ürünler (her ürün 2-3 gün) ✅ Tamamlandı

- [x] S8.1 — Yeni `Product` kaydı
- [x] S8.2 — Yeni modül tanımları
- [x] S8.3 — Yeni policy'ler
- [x] S8.4 — Sekme otomatik görünür
- [x] S8.5 — Ürün entegrasyonu (GlassSoft gibi) — ürün kayıtları admin panelinden yönetilebilir

**Doğrulama:** ✅ Yeni ürün tanımlanabilir, sekmeler otomatik görünür, demo ürün seed'i kaldırıldı. Tüm testler geçiyor.

---

## 9. İlerleme Takibi

| Sprint | Adı | Durum | İlerleme |
|--------|-----|-------|----------|
| 0 | Proje Kurulumu | ✅ Tamamlandı | 12/12 |
| 1 | Domain ve Veritabanı | ✅ Tamamlandı | 20/20 |
| 2 | Lisans Çekirdeği | ✅ Tamamlandı | 12/12 |
| 3 | Admin Panel — Temel | ✅ Tamamlandı | 14/14 |
| 4 | Admin Panel — İleri | ✅ Tamamlandı | 11/11 |
| 5 | Self-Service Portal | ✅ Tamamlandı | 9/9 |
| 6 | GlassSoft Entegrasyonu | ⚠️ Kısmen tamamlandı | 2/10 |
| 7 | Hardening ve Operasyon | ✅ Tamamlandı | 8/8 |
| 8+ | Yeni Ürünler | ✅ Tamamlandı | 5/5 |

**Toplam:** 93/101 görev bu repository kapsamında tamamlandı. Kalan 8 görev GlassSoft client repository'sinde uygulanacak entegrasyon işleridir.

### Durum Açıklamaları

- 🔲 Başlamadı
- 🔄 Devam ediyor
- ✅ Tamamlandı
- ⚠️ Kısmen tamamlandı / dış bağımlılık bekliyor

---

## 10. Teknik Notlar

### 10.1 Lisans Key Formatı

```
GS-2026-001-ABCD
│    │     │    │
│    │     │    └── 4 haneli checksum (rastgele)
│    │     └─────── 3 haneli sıra no
│    └───────────── Yıl
└────────────────── Ürün kodu (GS=GlassSoft)
```

### 10.2 License File Format (GlassSoft ile uyumlu)

```json
{
  "licenseId": "GS-2026-001-ABCD",
  "productId": "glasssoft",
  "customerName": "Örnek Cam A.Ş.",
  "installationId": "abc123def456...",
  "machineFingerprint": "a1b2c3d4e5f6...",
  "issuedAtUtc": "2026-06-27T00:00:00Z",
  "expiresAtUtc": "2027-06-27T23:59:59Z",
  "maxUsers": 20,
  "maxMachines": 7,
  "modules": ["Customers", "Sales", "Inventory", "Production", "Accounting"],
  "version": 2
}
// + RSA-3072/SHA-256 imzası
```

### 10.3 Cihaz Parmak İzi

```
CPU ID (ProcessorId)
  + Disk seri numarası (boot disk)
  + MAC adresi (ilk aktif ağ kartı)
  = SHA256 hash → "a1b2c3d4e5f6..."
```

### 10.4 Policy Süreleri

| Politika | Süre (gün) | Açıklama |
|----------|-----------|----------|
| Annual-1Year | 365 | 1 yıllık lisans |
| Annual-2Year | 730 | 2 yıllık lisans |
| Annual-3Year | 1095 | 3 yıllık lisans |
| Annual-4Year | 1460 | 4 yıllık lisans |
| Annual-5Year | 1825 | 5 yıllık lisans |

### 10.5 GlassSoft Modül Kodları

| Kod | Ad |
|-----|-----|
| Customers | Müşteriler |
| Sales | Satış |
| Inventory | Stok ve Ürünler |
| Production | Üretim |
| Purchasing | Satın Alma |
| Accounting | Muhasebe |
| Reports | Raporlar |
| Administration | Yönetim |

---

## 11. Production'a Almadan Önce Yapılacaklar

Bu repository derlenebilir ve testleri geçer durumdadır; canlı kullanım için aşağıdaki operasyonel adımlar tamamlanmalıdır.

- [ ] Production SQL Server üzerinde `.bak` dosyasını `LicensingPortal` adıyla restore et.
- [ ] `ConnectionStrings:DefaultConnection` değerini User Secrets veya server/app secret settings ile ver.
- [ ] RSA key pair üret (`dotnet run --project tools/LicensingPortal.Cli -- generate-key-pair`); `Licensing:PrivateKeyPem` değerini sadece sunucuda secret olarak sakla.
- [ ] Ürün kayıtlarındaki public key bilgisini GlassSoft istemcisinin offline doğrulamada kullanacağı public key ile eşleştir.
- [ ] `dotnet ef database update --project src/LicensingPortal.Infrastructure --startup-project src/LicensingPortal.Web` komutu ile migration'ları uygula.
- [ ] İlk admin seed için `AdminSeed:Email` ve `AdminSeed:Password` secret'larını yapılandır; bootstrap sonrası `AdminSeed:Enabled=false` yap.
- [ ] Admin panelden public API için API key üret ve GlassSoft istemcisine `Authorization: ApiKey <key>` olarak tanıt.
- [ ] GlassSoft repository'sindeki Sprint 6 client entegrasyon maddelerini uygula ve gerçek aktivasyon/offline açılış senaryosunu test et.
- [ ] HTTPS/reverse proxy, `X-Forwarded-For` ve yedekleme planını devreye al.

---

## Değişiklik Geçmişi

| Tarih | Değişiklik |
|-------|------------|
| 27.06.2026 | İlk oluşturuldu |
| 28.06.2026 | Sprint 2 tamamlandı; lisans servisleri, API endpoint'leri, unit + integration testler eklendi |
| 28.06.2026 | Sprint 3 tamamlandı; Identity login/logout, admin panel (dashboard, müşteri/kurulum/lisans/ürün CRUD), admin layout |
| 28.06.2026 | Sprint 4 tamamlandı; politika/modül CRUD, lisans yenileme/iptal/askıya alma, cihaz yönetimi, raporlar, audit log, e-posta bildirim şablonları ve arka plan servisi |
| 28.06.2026 | Sprint 5 tamamlandı; müşteri portalı (login, layout, lisans/cihaz/geçmiş/yenileme talebi sayfaları), CustomerUser kayıt ve şifre sıfırlama |
| 28.06.2026 | Sprint 6 yeniden değerlendirildi; LicensingPortal aktivasyon API'si hazır, GlassSoft client entegrasyonu ayrı repoda bekliyor |
| 28.06.2026 | Sprint 7 tamamlandı; API rate limiting, API key/rol yönetimi, webhook dispatcher, CLI aracı, dokümantasyon ve E2E testler |
| 28.06.2026 | Sprint 8+ tamamlandı; ürün CRUD, yeni ürün onboard akışı ve otomatik sekme görünürlüğü |
| 29.06.2026 | Demo ürün seed'i kaldırıldı; GlassSoft gerçek ürün denemesi için veri seti sadeleştirildi |
| 28.06.2026 | Roadmap gerçek kod durumuna göre düzeltildi; admin/customer route'larının MVC olduğu, GlassSoft client entegrasyonunun ayrı repoda tamamlanacağı ve production önkoşulları netleştirildi |
