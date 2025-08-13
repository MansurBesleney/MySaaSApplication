using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.AuditLogging.EntityFrameworkCore;

using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.Gdpr;
using Volo.Abp.TextTemplateManagement.EntityFrameworkCore;
using Volo.Saas.EntityFrameworkCore;
using Volo.Abp.LanguageManagement.EntityFrameworkCore;
using MySaaSApplication.Entities.Books;
using MySaaSApplication.Entities.Clients;
using MySaaSApplication.Entities.ReminderLogs;

namespace MySaaSApplication.Data;

public class MySaaSApplicationDbContext : AbpDbContext<MySaaSApplicationDbContext>
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<ReminderLog> ReminderLogs { get; set; }
    
    public const string DbTablePrefix = "App";
    public const string DbSchema = null;

    public MySaaSApplicationDbContext(DbContextOptions<MySaaSApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigureSettingManagement();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigurePermissionManagement();
        builder.ConfigureBlobStoring();
        builder.ConfigureIdentityPro();
        builder.ConfigureOpenIddictPro();
        builder.ConfigureGdpr();
        builder.ConfigureLanguageManagement();
        builder.ConfigureSaas();
        builder.ConfigureTextTemplateManagement();
        
        builder.Entity<Book>(b =>
        {
            b.ToTable(DbTablePrefix + "Books",
                DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
        });
        
        builder.Entity<Client>(b =>
        {
            b.ToTable(DbTablePrefix + "Clients", DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Email).HasMaxLength(256);
            
            // Indexes for performance
            b.HasIndex(x => x.SubscriptionEnd);
            b.HasIndex(x => x.IsActive);
            b.HasIndex(x => new { x.IsActive, x.SubscriptionEnd });
        });
        
        builder.Entity<ReminderLog>(b =>
        {
            b.ToTable(DbTablePrefix + "ReminderLogs", DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            
            b.Property(x => x.Channel).IsRequired().HasMaxLength(50);
            b.Property(x => x.Notes).HasMaxLength(500);
            
            // Configure relationship
            b.HasOne(x => x.Client)
                .WithMany(x => x.ReminderLogs)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
                
            // Indexes for performance
            b.HasIndex(x => x.ClientId);
            b.HasIndex(x => x.ReminderDate);
            b.HasIndex(x => new { x.ClientId, x.ReminderDate });
        });
        
        /* Configure your own entities here */
    }
}

