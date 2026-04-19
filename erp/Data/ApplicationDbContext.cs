using Microsoft.EntityFrameworkCore;
using erp.Models;

namespace erp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<InventoryMovement> InventoryMovements { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Purchase> Purchases { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Product relationships
        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Product)
            .WithMany(p => p.Sales)
            .HasForeignKey(s => s.ProductId);

        modelBuilder.Entity<InventoryMovement>()
            .HasOne(m => m.Product)
            .WithMany(p => p.Movements)
            .HasForeignKey(m => m.ProductId);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Customer)
            .WithMany()
            .HasForeignKey(t => t.CustomerId);

        // Configure Decimals
        modelBuilder.Entity<Employee>().Property(e => e.Salary).HasPrecision(18, 2);
        modelBuilder.Entity<Expense>().Property(e => e.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Purchase>().Property(p => p.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Purchase>().Property(p => p.TotalPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(s => s.TotalPrice).HasPrecision(18, 2);

        // Seed some data
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser { Id = 1, Username = "admin", Password = "123", Role = "Admin" },
            new AppUser { Id = 10, Username = "heshamabbas952@gmail.com", Password = "He@159357", Role = "Admin" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "أرز بسمتي (1 كجم)", Price = 85, Stock = 500 },
            new Product { Id = 2, Name = "زيت عباد الشمس (1 لتر)", Price = 75, Stock = 300 },
            new Product { Id = 3, Name = "مكرونة إيطالي (500 جم)", Price = 15, Stock = 1000 },
            new Product { Id = 4, Name = "علبة تونة قطعة واحدة", Price = 45, Stock = 200 },
            new Product { Id = 5, Name = "سكر أبيض فاخر (1 كجم)", Price = 35, Stock = 50 }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "سوبر ماركت الأمانة", Email = "amana@example.com", Phone = "01012345678", Address = "شارع التحرير، القاهرة", IsEmailVerified = true, EnabledServices = "All" },
            new Customer { Id = 2, Name = "مطاعم مأكولات الشرق", Email = "east@example.com", Phone = "01122334455", Address = "وسط البلد، الإسكندرية", IsEmailVerified = true, EnabledServices = "All" }
        );

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "شركة الوادي للصناعات الغذائية", Phone = "01234567890" },
            new Supplier { Id = 2, Name = "مجموعة النيل للاستيراد والتصدير", Phone = "01555667788" }
        );
    }
}
