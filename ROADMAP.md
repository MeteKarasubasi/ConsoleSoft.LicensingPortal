# ConsoleSoft.LicensingPortal — Geliştirme Roadmap'i

> **Merkezi Lisans Yönetim Paneli** — Tüm ürünler (GlassSoft, X, Y, Z) için lisans üretimi, aktivasyonu, takibi ve yönetimi.

**Başlangıç:** 27 Haziran 2026  
**Durum:** Planlama tamam, implementation başlıyor

---

## 1. Proje Özeti

ConsoleSoft.LicensingPortal, ConsoleSoft'un tüm yazılım ürünleri için merkezi lisans yönetim sistemidir. Ayrı bir repository'de geliştirilir, GlassSoft ve diğer ürünler API üzerinden bu sistemle konuşur.

### Temel Kararlar

| Karar | Seçim | Gerekçe |
|-------|-------|---------|
| Repository | Ayrı repo (`ConsoleSoft.LicensingPortal`) | Ürünlerden bağımsız ölçekleme |
| Teknoloji | .NET 10, EF Core 10, SQL Server, ASP.NET Core MVC + Web API | GlassSoft ile aynı ekosistem |
| Private key saklama | Environment secret / güvenli dosya ($0) | En düşük maliyet, ileride Key Vault |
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
└── ConsoleSoft.LicensingPortal.sln
```

### 2.2 Teknoloji Yığını

- **Runtime:** .NET 10
- **Web:** ASP.NET Core MVC + Web API
- **ORM:** EF Core 10
- **Veritabanı:** SQL Server
- **Kimlik doğrulama:** ASP.NET Core Identity (panel), API Key ( ürün entegrasyonu)
- **Kriptografi:** RSA-3072/SHA-256 (GlassSoft ile uyumlu)
- **UI:** AdminLTE / Bootstrap (GlassSoft ile tutarlı)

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
5. Müşteriye key iletilir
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

### 5.2 Admin API (Panelin kullandığı)

| Endpoint | Method | Açıklama |
|----------|--------|----------|
| `/api/v1/products` | GET/POST | Ürün listesi/ekleme |
| `/api/v1/products/{id}/features` | GET/POST | Ürün modülleri |
| `/api/v1/products/{id}/policies` | GET/POST | Ürün politikaları |
| `/api/v1/customers` | GET/POST | Müşteri listesi/ekleme |
| `/api/v1/installations` | GET/POST | Kurulum listesi/ekleme |
| `/api/v1/licenses` | GET/POST | Lisans listesi/oluşturma |
| `/api/v1/licenses/{id}/renew` | POST | Yenileme |
| `/api/v1/licenses/{id}/revoke` | POST | İptal |
| `/api/v1/licenses/{id}/history` | GET | Geçmiş |
| `/api/v1/machines` | GET/POST | Cihaz yönetimi |
| `/api/v1/machines/{id}/deactivate` | POST | Cihaz deaktive |
| `/api/v1/reports/expiring` | GET | Süresi yaklaşanlar |
| `/api/v1/reports/expired` | GET | Süresi dolanlar |
| `/api/v1/audit-logs` | GET | Audit log |

### 5.3 Self-Service API (Müşteri portalının kullandığı)

| Endpoint | Method | Açıklama |
|----------|--------|----------|
| `/api/v1/portal/login` | POST | Müşteri girişi |
| `/api/v1/portal/licenses` | GET | Lisanslarım |
| `/api/v1/portal/licenses/{id}/machines` | GET | Cihazlarım |
| `/api/v1/portal/licenses/{id}/machines/{machineId}/deactivate` | POST | Cihaz deaktive |
| `/api/v1/portal/licenses/{id}/renewal-request` | POST | Yenileme talebi |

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

### Sprint 2: Lisans Çekirdeği (7-10 gün)

- [ ] S2.1 — `ILicenseGeneratorService` arayüzü
- [ ] S2.2 — `LicenseGeneratorService` (RSA imzalı license.json üretimi)
- [ ] S2.3 — `ILicenseValidatorService` arayüzü
- [ ] S2.4 — `LicenseValidatorService` (offline doğrulama)
- [ ] S2.5 — `IMachineFingerprintService` arayüzü
- [ ] S2.6 — `MachineFingerprintService` (CPU + Disk + MAC → SHA256)
- [ ] S2.7 — License key formatı: `{PRODUCT}-{YEAR}-{SEQ}-{CHECKSUM}`
- [ ] S2.8 — `POST /api/v1/licenses/activate` endpoint
- [ ] S2.9 — `POST /api/v1/licenses/validate` endpoint
- [ ] S2.10 — API Key authentication middleware
- [ ] S2.11 — Unit testler (generator, validator, fingerprint)
- [ ] S2.12 — Aktivasyon akışı integration testi

**Doğrulama:** License üretilebilir, imzalanabilir, doğrulanabilir. Aktivasyon endpoint'i çalışır.

---

### Sprint 3: Admin Panel — Temel (10-14 gün)

- [ ] S3.1 — Identity kurulumu (login, logout, roller)
- [ ] S3.2 — Layout + sidebar (ürün sekmeli)
- [ ] S3.3 — Dashboard (KPI kartları)
- [ ] S3.4 — Müşteri listesi sayfası
- [ ] S3.5 — Müşteri oluşturma/düzenleme
- [ ] S3.6 — Müşteri detay sayfası
- [ ] S3.7 — Kurulum listesi sayfası
- [ ] S3.8 — Kurulum oluşturma/düzenleme
- [ ] S3.9 — Kurulum detay sayfası
- [ ] S3.10 — Lisans listesi sayfası (filtreleme, sayfalama)
- [ ] S3.11 — Lisans oluşturma sihirbazı (adım adım)
- [ ] S3.12 — Lisans detay sayfası
- [ ] S3.13 — Ürün listesi ve sekmeler
- [ ] S3.14 — `dotnet build` ve UI doğrula

**Doğrulama:** Panelde müşteri, kurulum, lisans oluşturulabilir ve görüntülenebilir.

---

### Sprint 4: Admin Panel — İleri (7-10 gün)

- [ ] S4.1 — Politika yönetimi (1Y-5Y CRUD)
- [ ] S4.2 — Modül/özellik yönetimi CRUD
- [ ] S4.3 — Lisans yenileme akışı
- [ ] S4.4 — Lisans iptal/askıya alma
- [ ] S4.5 — Cihaz yönetimi sayfası (deaktive etme)
- [ ] S4.6 — Raporlar: Süresi dolanlar
- [ ] S4.7 — Raporlar: Süresi yaklaşanlar (30/15/7 gün)
- [ ] S4.8 — Raporlar: Ürün bazlı lisans dağılımı
- [ ] S4.9 — Audit log sayfası
- [ ] S4.10 — E-posta bildirim şablonları
- [ ] S4.11 — Bildirim gönderim servisi (background)

**Doğrulama:** Tüm CRUD işlemleri çalışır, raporlar doğru veri gösterir.

---

### Sprint 5: Self-Service Portal (7-10 gün)

- [ ] S5.1 — Müşteri login ekranı
- [ ] S5.2 — Portal layout (müşteri tarafı)
- [ ] S5.3 — Lisanslarım sayfası (geri sayım, durum)
- [ ] S5.4 — Lisans detay sayfası (modüller, limitler)
- [ ] S5.5 — Cihazlarım listesi
- [ ] S5.6 — Cihaz deaktive etme
- [ ] S5.7 — Yenileme talebi formu
- [ ] S5.8 — Geçmiş sayfası
- [ ] S5.9 — CustomerUser kayıt ve şifre sıfırlama

**Doğrulama:** Müşteri giriş yapar, lisanslarını görür, cihaz yönetir, yenileme talebi gönderir.

---

### Sprint 6: GlassSoft Entegrasyonu (7-10 gün)

- [ ] S6.1 — GlassSoft'ta `MachineFingerprintService` oluştur
- [ ] S6.2 — GlassSoft'ta `LicenseActivationController` + View (key ekranı)
- [ ] S6.3 — `FileLicenseService.ActivateAsync` (online aktivasyon)
- [ ] S6.4 — `LicenseMiddleware` güncelleme (key ekranına yönlendirme)
- [ ] S6.5 — `LicensePayload` v2 (yeni alanlar)
- [ ] S6.6 — `LicenseController` UI güncelleme (geri sayım, modüller, cihaz listesi)
- [ ] S6.7 — `appsettings.json` güncelleme (ServerUrl, ApiKey)
- [ ] S6.8 — `UsersController` maxUsers kontrolü korunur
- [ ] S6.9 — End-to-end test: GlassSoft → activate → offline çalışma
- [ ] S6.10 — 11. cihaz reddi testi

**Doğrulama:** GlassSoft lisans key ile aktivasyon yapar, offline çalışır, cihaz limiti uygulanır.

---

### Sprint 7: Hardening ve Operasyon (5-7 gün)

- [ ] S7.1 — API rate limiting
- [ ] S7.2 — API key yönetimi sayfası
- [ ] S7.3 — Rol/yetki yönetimi sayfası
- [ ] S7.4 — Webhook dispatch altyapısı (opsiyonel)
- [ ] S7.5 — CLI aracı (toplu lisans üretimi)
- [ ] S7.6 — API dokümantasyonu
- [ ] S7.7 — Deployment dokümantasyonu
- [ ] S7.8 — E2E testler

**Doğrulama:** Production-ready, dokümante edilmiş, test edilmiş.

---

### Sprint 8+: Yeni Ürünler (her ürün 2-3 gün)

- [ ] S8.1 — Yeni `Product` kaydı
- [ ] S8.2 — Yeni modül tanımları
- [ ] S8.3 — Yeni policy'ler
- [ ] S8.4 — Sekme otomatik görünür
- [ ] S8.5 — Ürün entegrasyonu (GlassSoft gibi)

---

## 9. İlerleme Takibi

| Sprint | Adı | Durum | İlerleme |
|--------|-----|-------|----------|
| 0 | Proje Kurulumu | ✅ Tamamlandı | 12/12 |
| 1 | Domain ve Veritabanı | ✅ Tamamlandı | 20/20 |
| 2 | Lisans Çekirdeği | 🔲 Başlamadı | 0/12 |
| 3 | Admin Panel — Temel | 🔲 Başlamadı | 0/14 |
| 4 | Admin Panel — İleri | 🔲 Başlamadı | 0/11 |
| 5 | Self-Service Portal | 🔲 Başlamadı | 0/9 |
| 6 | GlassSoft Entegrasyonu | 🔲 Başlamadı | 0/10 |
| 7 | Hardening ve Operasyon | 🔲 Başlamadı | 0/8 |

**Toplam:** 96 görev

### Durum Açıklamaları

- 🔲 Başlamadı
- 🔄 Devam ediyor
- ✅ Tamamlandı
- ⚠️ Bloke edildi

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

## Değişiklik Geçmişi

| Tarih | Değişiklik |
|-------|------------|
| 27.06.2026 | İlk oluşturuldu |
