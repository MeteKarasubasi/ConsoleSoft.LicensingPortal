# SQL Server .bak Teslim Notu

Bu dosya, SQL Server uzerinde restore edilecek yerel veritabani yedegi icindir.

## Yedek Dosyasi

Yedek dosyasi:

`artifacts/LicensingPortalLocalBak_20260630_173407.bak`

Icerik:

- EF Core migration'lari uygulanmis tam sema
- GlassSoft urun ve lisans politika seed'leri
- E-posta template seed'leri
- Standart admin rolleri: `Admin`, `Operator`, `Support`, `Auditor`
- Demo musteri, lisans, kurulum ve API anahtari kaydi yok
- Varsayilan admin kullanicisi/parolasi yok

## SQL Server Restore

SQL Server Management Studio uzerinden:

1. Databases uzerinde sag tikla.
2. Restore Database sec.
3. Source olarak Device sec ve `.bak` dosyasini ekle.
4. Destination database adini `LicensingPortal` yap.
5. Files sekmesinde dosya yollarinin sunucuda gecerli oldugunu kontrol et.
6. Restore et.

T-SQL ile ornek:

```sql
RESTORE DATABASE [LicensingPortal]
FROM DISK = N'C:\Backups\LicensingPortalLocalBak_20260630_173407.bak'
WITH
    MOVE N'LicensingPortalLocalBak' TO N'C:\SQLData\LicensingPortal.mdf',
    MOVE N'LicensingPortalLocalBak_log' TO N'C:\SQLData\LicensingPortal_log.ldf',
    REPLACE,
    RECOVERY,
    STATS = 10;
```

Sunucudaki veri/log klasorleri farkliysa `MOVE` yollarini sunucuya gore degistirin.

## Uygulama Baglanti Bilgisi

Restore tamamlandiktan sonra uygulama icin gereken connection string formatı:

```text
Server=<server-adresi>,1433;Initial Catalog=LicensingPortal;User ID=<sql-user>;Password=<sql-password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connection Timeout=30;
```

Prod ortamda bu deger `.env` dosyasina yazilmayacak; secret/app setting olarak verilecek:

```text
ConnectionStrings__DefaultConnection=<connection-string>
```

## Ilk Admin Bootstrap

Yedegin icinde bilincli olarak admin parolasi bulunmaz. Sunucuda ilk admin kullanicisini olusturmak icin uygulama ilk calistirmada su secret/app setting degerleriyle baslatilir:

```text
AdminSeed__Enabled=true
AdminSeed__Email=<admin-email>
AdminSeed__Password=<guclu-gecici-parola>
AdminSeed__FirstName=<ad>
AdminSeed__LastName=<soyad>
```

Admin olustuktan sonra `AdminSeed__Enabled=false` yapilmali ve uygulama yeniden baslatilmalidir.
