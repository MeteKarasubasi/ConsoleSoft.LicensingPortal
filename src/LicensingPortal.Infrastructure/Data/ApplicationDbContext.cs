using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<PortalUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Core
    public DbSet<Product> Products => Set<Product>();
    public DbSet<LicensePolicy> LicensePolicies => Set<LicensePolicy>();
    public DbSet<Feature> Features => Set<Feature>();

    // Customers
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
    public DbSet<CustomerUser> CustomerUsers => Set<CustomerUser>();

    // Installations & Licenses
    public DbSet<Installation> Installations => Set<Installation>();
    public DbSet<License> Licenses => Set<License>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<LicenseHistory> LicenseHistories => Set<LicenseHistory>();
    public DbSet<ActivationLog> ActivationLogs => Set<ActivationLog>();
    public DbSet<RenewalRequest> RenewalRequests => Set<RenewalRequest>();

    // Security
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    // Audit & Notifications
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<EmailTemplate> EmailTemplates => Set<EmailTemplate>();
    public DbSet<WebhookSubscription> WebhookSubscriptions => Set<WebhookSubscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Identity table names
        builder.Entity<PortalUser>(b => b.ToTable("PortalUsers"));

        // Product
        builder.Entity<Product>(b =>
        {
            b.HasIndex(p => p.Code).IsUnique();
            b.Property(p => p.Code).HasMaxLength(50);
            b.Property(p => p.Name).HasMaxLength(100);
            b.HasData(
                new Product
                {
                    Id = 1,
                    Name = "GlassSoft",
                    Code = "glassoft",
                    Description = "Cam sektörüne özel ERP yazılımı",
                    PublicKeyPem = "",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc)
                });
        });

        // LicensePolicy
        builder.Entity<LicensePolicy>(b =>
        {
            b.HasIndex(p => new { p.ProductId, p.Name }).IsUnique();
            b.Property(p => p.Name).HasMaxLength(100);
            b.Property(p => p.AllowedFeaturesJson).HasColumnType("nvarchar(max)");
            b.HasData(
                new LicensePolicy { Id = 1, ProductId = 1, Name = "Annual-1Year", Type = LicenseType.Subscription, DefaultValidityDays = 365, AllowedFeaturesJson = "[]", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new LicensePolicy { Id = 2, ProductId = 1, Name = "Annual-2Year", Type = LicenseType.Subscription, DefaultValidityDays = 730, AllowedFeaturesJson = "[]", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new LicensePolicy { Id = 3, ProductId = 1, Name = "Annual-3Year", Type = LicenseType.Subscription, DefaultValidityDays = 1095, AllowedFeaturesJson = "[]", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new LicensePolicy { Id = 4, ProductId = 1, Name = "Annual-4Year", Type = LicenseType.Subscription, DefaultValidityDays = 1460, AllowedFeaturesJson = "[]", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new LicensePolicy { Id = 5, ProductId = 1, Name = "Annual-5Year", Type = LicenseType.Subscription, DefaultValidityDays = 1825, AllowedFeaturesJson = "[]", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) });
        });

        // Feature
        builder.Entity<Feature>(b =>
        {
            b.HasIndex(f => new { f.ProductId, f.Code }).IsUnique();
            b.Property(f => f.Code).HasMaxLength(50);
            b.Property(f => f.Name).HasMaxLength(100);
            b.HasData(
                new Feature { Id = 1, ProductId = 1, Code = "Customers", Name = "Müşteriler", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 2, ProductId = 1, Code = "Sales", Name = "Satış", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 3, ProductId = 1, Code = "Inventory", Name = "Stok ve Ürünler", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 4, ProductId = 1, Code = "Production", Name = "Üretim", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 5, ProductId = 1, Code = "Purchasing", Name = "Satın Alma", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 6, ProductId = 1, Code = "Accounting", Name = "Muhasebe", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 7, ProductId = 1, Code = "Reports", Name = "Raporlar", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) },
                new Feature { Id = 8, ProductId = 1, Code = "Administration", Name = "Yönetim", CreatedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc) });
        });

        // Customer
        builder.Entity<Customer>(b =>
        {
            b.HasIndex(c => c.TaxNumber).IsUnique();
            b.Property(c => c.TaxNumber).HasMaxLength(50);
            b.Property(c => c.Name).HasMaxLength(150);
            b.Property(c => c.Email).HasMaxLength(100);
            b.Property(c => c.Phone).HasMaxLength(30);
            b.Property(c => c.Address).HasMaxLength(500);
            b.Property(c => c.City).HasMaxLength(50);
            b.Property(c => c.Country).HasMaxLength(50);
            b.Property(c => c.Notes).HasMaxLength(500);
            b.HasQueryFilter(c => !c.IsDeleted);
        });


        // CustomerContact
        builder.Entity<CustomerContact>(b =>
        {
            b.Property(c => c.Email).HasMaxLength(100);
            b.Property(c => c.Phone).HasMaxLength(30);
            b.Property(c => c.Title).HasMaxLength(50);
            b.HasQueryFilter(c => !c.Customer.IsDeleted);
        });

        // CustomerUser
        builder.Entity<CustomerUser>(b =>
        {
            b.HasIndex(c => c.Email).IsUnique();
            b.Property(c => c.Email).HasMaxLength(100);
            b.Property(c => c.FirstName).HasMaxLength(50);
            b.Property(c => c.LastName).HasMaxLength(50);
            b.HasQueryFilter(c => !c.Customer.IsDeleted);
        });

        // Installation
        builder.Entity<Installation>(b =>
        {
            b.HasIndex(i => i.InstallationId).IsUnique();
            b.Property(i => i.InstallationId).HasMaxLength(32);
            b.Property(i => i.Name).HasMaxLength(100);
            b.Property(i => i.Environment).HasMaxLength(20);
            b.Property(i => i.HardwareFingerprint).HasMaxLength(64);
            b.Property(i => i.IpAddress).HasMaxLength(45);

            b.HasOne(i => i.Product)
                .WithMany(p => p.Installations)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(i => i.Customer)
                .WithMany(c => c.Installations)
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasQueryFilter(i => !i.Customer.IsDeleted);
        });

        // License
        builder.Entity<License>(b =>
        {
            b.HasIndex(l => l.LicenseKey).IsUnique();
            b.Property(l => l.LicenseKey).HasMaxLength(50);
            b.Property(l => l.ModulesJson).HasColumnType("nvarchar(max)");
            b.Property(l => l.LicenseFileJson).HasColumnType("nvarchar(max)");
            b.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
            b.Property(l => l.Notes).HasMaxLength(500);

            b.HasOne(l => l.Installation)
                .WithMany(i => i.Licenses)
                .HasForeignKey(l => l.InstallationId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(l => l.LicensePolicy)
                .WithMany(p => p.Licenses)
                .HasForeignKey(l => l.LicensePolicyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Machine
        builder.Entity<Machine>(b =>
        {
            b.HasIndex(m => new { m.LicenseId, m.Fingerprint }).IsUnique();
            b.Property(m => m.Fingerprint).HasMaxLength(64);
            b.Property(m => m.Name).HasMaxLength(100);
            b.Property(m => m.OsInfo).HasMaxLength(200);
        });

        // LicenseHistory
        builder.Entity<LicenseHistory>(b =>
        {
            b.Property(h => h.Action).HasConversion<string>().HasMaxLength(20);
            b.Property(h => h.PerformedBy).HasMaxLength(100);
            b.Property(h => h.Notes).HasMaxLength(500);
        });

        // ActivationLog
        builder.Entity<ActivationLog>(b =>
        {
            b.Property(a => a.MachineFingerprint).HasMaxLength(64);
            b.Property(a => a.Action).HasMaxLength(20);
            b.Property(a => a.IpAddress).HasMaxLength(45);
            b.Property(a => a.Message).HasMaxLength(500);
        });

        // ApiKey
        builder.Entity<ApiKey>(b =>
        {
            b.HasIndex(a => a.KeyPrefix).IsUnique();
            b.Property(a => a.KeyPrefix).HasMaxLength(10);
            b.Property(a => a.Name).HasMaxLength(100);
            b.Property(a => a.Scopes).HasMaxLength(200);
            b.Property(a => a.CreatedBy).HasMaxLength(100);
        });

        // RenewalRequest
        builder.Entity<RenewalRequest>(b =>
        {
            b.Property(r => r.Status).HasMaxLength(20);
            b.Property(r => r.Notes).HasMaxLength(500);
        });

        // AuditLog
        builder.Entity<AuditLog>(b =>
        {
            b.Property(a => a.EntityType).HasMaxLength(50);
            b.Property(a => a.EntityId).HasMaxLength(50);
            b.Property(a => a.Action).HasMaxLength(20);
            b.Property(a => a.UserName).HasMaxLength(100);
            b.Property(a => a.DetailsJson).HasColumnType("nvarchar(max)");
        });

        // EmailTemplate
        builder.Entity<EmailTemplate>(b =>
        {
            b.Property(e => e.Name).HasMaxLength(100);
            b.Property(e => e.Subject).HasMaxLength(200);
            b.Property(e => e.Body).HasColumnType("nvarchar(max)");
            b.HasIndex(e => e.Name).IsUnique();
            b.HasData(
                new EmailTemplate
                {
                    Id = 1,
                    Name = "LicenseExpiring30Days",
                    Subject = "Lisansınızın Süresi Dolmak Üzere - {LicenseKey}",
                    Body = "Sayın {CustomerName},<br/><br/>Lisansınız <strong>{LicenseKey}</strong> için son kullanma tarihi <strong>{ExpiresAtUtc}</strong> olarak görünmektedir. Yenileme işlemi için lütfen bizimle iletişime geçin.<br/><br/>Saygılarımızla,<br/>ConsoleSoft",
                    IsActive = true
                },
                new EmailTemplate
                {
                    Id = 2,
                    Name = "LicenseExpired",
                    Subject = "Lisansınızın Süresi Doldu - {LicenseKey}",
                    Body = "Sayın {CustomerName},<br/><br/>Lisansınız <strong>{LicenseKey}</strong> için son kullanma tarihi <strong>{ExpiresAtUtc}</strong> itibarıyla sona ermiştir. Erişiminizi sürdürmek için lütfen lisansınızı yenileyin.<br/><br/>Saygılarımızla,<br/>ConsoleSoft",
                    IsActive = true
                });
        });

        // WebhookSubscription
        builder.Entity<WebhookSubscription>(b =>
        {
            b.Property(w => w.Url).HasMaxLength(500);
            b.Property(w => w.Events).HasMaxLength(500);
            b.Property(w => w.Secret).HasMaxLength(200);
        });

        // Global soft delete query filter for BaseEntity
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(LicensingPortal.Domain.Common.BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, [builder]);
            }
        }
    }

    private static void SetSoftDeleteFilter<T>(ModelBuilder builder) where T : LicensingPortal.Domain.Common.BaseEntity
    {
        builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
    }
}
