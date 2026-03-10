using Microsoft.EntityFrameworkCore;
using MikePhones.Domain.Entities;

namespace MikePhones.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<RepairRequest> RepairRequests => Set<RepairRequest>();
    public DbSet<PhoneSellRequest> PhoneSellRequests => Set<PhoneSellRequest>();
    public DbSet<AdminNotification> AdminNotifications => Set<AdminNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("Users");
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Email).HasMaxLength(200);
            builder.Property(x => x.FullName).HasMaxLength(160);
            builder.Property(x => x.PasswordHash).HasMaxLength(500);
            builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<Customer>(builder =>
        {
            builder.ToTable("Customers");
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Email).HasMaxLength(200);
            builder.Property(x => x.FullName).HasMaxLength(160);
            builder.Property(x => x.PhoneNumber).HasMaxLength(40);
            builder.Property(x => x.DeliveryAddress).HasMaxLength(500);
        });

        modelBuilder.Entity<Category>(builder =>
        {
            builder.ToTable("Categories");
            builder.HasIndex(x => x.Name).IsUnique();
            builder.HasIndex(x => x.Slug).IsUnique();
            builder.Property(x => x.Name).HasMaxLength(120);
            builder.Property(x => x.Slug).HasMaxLength(140);
            builder.Property(x => x.Description).HasMaxLength(600);
        });

        modelBuilder.Entity<Product>(builder =>
        {
            builder.ToTable("Products");
            builder.Property(x => x.Name).HasMaxLength(160);
            builder.Property(x => x.Brand).HasMaxLength(120);
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.Property(x => x.Rating).HasPrecision(4, 2);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductImage>(builder =>
        {
            builder.ToTable("ProductImages");
            builder.Property(x => x.ImageUrl).HasMaxLength(500);
            builder.HasOne(x => x.Product)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductReview>(builder =>
        {
            builder.ToTable("ProductReviews");
            builder.Property(x => x.ReviewerName).HasMaxLength(120);
            builder.Property(x => x.Comment).HasMaxLength(500);
            builder.HasOne(x => x.Product)
                .WithMany(x => x.Reviews)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(builder =>
        {
            builder.ToTable("Orders");
            builder.Property(x => x.CustomerName).HasMaxLength(140);
            builder.Property(x => x.CustomerPhone).HasMaxLength(40);
            builder.Property(x => x.CustomerEmail).HasMaxLength(200);
            builder.Property(x => x.DeliveryAddress).HasMaxLength(500);
            builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.PaymentOption).HasConversion<string>().HasMaxLength(30);

            builder.HasOne(x => x.Customer)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.ToTable("OrderItems");
            builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
            builder.Property(x => x.TotalPrice).HasPrecision(18, 2);
            builder.HasOne(x => x.Order)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Product)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RepairRequest>(builder =>
        {
            builder.ToTable("Repairs");
            builder.Property(x => x.CustomerName).HasMaxLength(140);
            builder.Property(x => x.CustomerPhone).HasMaxLength(40);
            builder.Property(x => x.CustomerEmail).HasMaxLength(200);
            builder.Property(x => x.PhoneBrand).HasMaxLength(120);
            builder.Property(x => x.PhoneModel).HasMaxLength(120);
            builder.Property(x => x.RepairService).HasMaxLength(120);
            builder.Property(x => x.IssueDescription).HasMaxLength(1200);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<PhoneSellRequest>(builder =>
        {
            builder.ToTable("PhoneSellRequests");
            builder.Property(x => x.CustomerName).HasMaxLength(140);
            builder.Property(x => x.CustomerPhone).HasMaxLength(40);
            builder.Property(x => x.CustomerEmail).HasMaxLength(200);
            builder.Property(x => x.PhoneBrand).HasMaxLength(120);
            builder.Property(x => x.PhoneModel).HasMaxLength(120);
            builder.Property(x => x.StorageSize).HasMaxLength(40);
            builder.Property(x => x.ExpectedPrice).HasPrecision(18, 2);
            builder.Property(x => x.ImageUrlsJson).HasMaxLength(4000);
            builder.Property(x => x.AdditionalNotes).HasMaxLength(1200);
            builder.Property(x => x.Condition).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<AdminNotification>(builder =>
        {
            builder.ToTable("AdminNotifications");
            builder.Property(x => x.Title).HasMaxLength(120);
            builder.Property(x => x.Message).HasMaxLength(500);
            builder.Property(x => x.Type).HasMaxLength(40);
        });
    }
}
