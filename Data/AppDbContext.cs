
using Microsoft.EntityFrameworkCore;
using OrderSystem.Models;

namespace OrderSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PartnerProduct> PartnerProducts => Set<PartnerProduct>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PartnerProduct>()
            .HasKey(pp => new { pp.PartnerId, pp.ProductId });

        modelBuilder.Entity<PartnerProduct>()
            .HasOne(pp => pp.Partner)
            .WithMany(p => p.PartnerProducts)
            .HasForeignKey(pp => pp.PartnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PartnerProduct>()
            .HasOne(pp => pp.Product)
            .WithMany(p => p.PartnerProducts)
            .HasForeignKey(pp => pp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public static class SeedData
{
    public static void EnsureSeeded(AppDbContext db)
    {
        if (!db.Partners.Any())
        {
            db.Partners.AddRange(
                new Partner { PartnerType = "Юридический", Name = "ООО Партнёр-А", LegalAddress="ул. Пример, 1", Phone="+7 900 000 00 01", Rating=10 },
                new Partner { PartnerType = "Дистрибьютор", Name = "ИП Партнёр-Б", LegalAddress="ул. Друг, 2", Phone="+7 900 000 00 02", Rating=8 }
            );
        }

        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Name="Товар A", Unit="шт", BasePrice=100.00m },
                new Product { Name="Товар B", Unit="шт", BasePrice=50.50m },
                new Product { Name="Товар C", Unit="упак", BasePrice=250.75m }
            );
        }
        db.SaveChanges();

        if (!db.PartnerProducts.Any())
        {
            var p1 = db.Partners.First().Id;
            var p2 = db.Partners.Skip(1).First().Id;
            var prodA = db.Products.First(x=>x.Name=="Товар A").Id;
            var prodB = db.Products.First(x=>x.Name=="Товар B").Id;
            var prodC = db.Products.First(x=>x.Name=="Товар C").Id;

            db.PartnerProducts.AddRange(
                new PartnerProduct { PartnerId=p1, ProductId=prodA, MinPrice=95.00m },
                new PartnerProduct { PartnerId=p1, ProductId=prodB, MinPrice=48.00m },
                new PartnerProduct { PartnerId=p2, ProductId=prodB, MinPrice=49.50m },
                new PartnerProduct { PartnerId=p2, ProductId=prodC, MinPrice=240.00m }
            );
            db.SaveChanges();
        }
    }
}
