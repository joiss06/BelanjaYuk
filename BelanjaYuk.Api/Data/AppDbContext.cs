using Microsoft.EntityFrameworkCore;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

    public DbSet<MsUser> MsUsers => Set<MsUser>();
    public DbSet<MsUserPassword> MsUserPasswords => Set<MsUserPassword>();
    public DbSet<MsUserSeller> MsUserSellers => Set<MsUserSeller>();
    public DbSet<MsProduct> MsProducts => Set<MsProduct>();
    public DbSet<TrProductImages> TrProductImages => Set<TrProductImages>();
    public DbSet<TrBuyerCart> TrBuyerCarts => Set<TrBuyerCart>();
    public DbSet<TrBuyerTransaction> TrBuyerTransactions => Set<TrBuyerTransaction>();
    public DbSet<TrBuyerTransactionDetail> TrBuyerTransactionDetails => Set<TrBuyerTransactionDetail>();
    public DbSet<LtPayment> LtPayments => Set<LtPayment>();
    public DbSet<TrHomeAddress> TrHomeAddresses => Set<TrHomeAddress>();
    public DbSet<LtGender> LtGenders => Set<LtGender>();
    public DbSet<LtCategory> LtCategories => Set<LtCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LtCategory>().HasKey(c => c.IdCategory); // paksa EF tahu primary key
        modelBuilder.Entity<LtGender>().HasKey(g => g.IdGender);
        modelBuilder.Entity<LtPayment>().HasKey(p => p.IdPayment);
        modelBuilder.Entity<MsProduct>().HasKey(p => p.IdProduct);
        modelBuilder.Entity<MsUser>().HasKey(u => u.IdUser);
        modelBuilder.Entity<MsUserPassword>().HasKey(p => p.IdUserPassword);
        modelBuilder.Entity<MsUserSeller>().HasKey(s => s.IdUserSeller);
        modelBuilder.Entity<TrProductImages>().HasKey(i => i.IdProductImages);
        modelBuilder.Entity<TrBuyerCart>().HasKey(c => c.IdBuyerCart);
        modelBuilder.Entity<TrBuyerTransaction>().HasKey(t => t.IdBuyerTransaction);
        modelBuilder.Entity<TrBuyerTransactionDetail>().HasKey(td => td.IdBuyerTransactionDetail);
        modelBuilder.Entity<TrHomeAddress>().HasKey(a => a.IdhomeAddress);
        modelBuilder.Entity<LtGender>().HasData(
            new LtGender { IdGender = "g1", GenderName = "Male", IsActive = true },
            new LtGender { IdGender = "g2", GenderName = "Female", IsActive = true }
        );

        modelBuilder.Entity<LtPayment>().HasData(
            new LtPayment { IdPayment = "p1", PaymentName = "Cash", IsActive = true },
            new LtPayment { IdPayment = "p2", PaymentName = "Transfer", IsActive = true }
        );

        // Using SHA256 to hash the default password "Password123!" for seeded users
        var defaultPasswordHash = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.Create()
            .ComputeHash(System.Text.Encoding.UTF8.GetBytes("Password123!")));

        modelBuilder.Entity<MsUser>().HasData(
            new MsUser
            {
                IdUser = "u1",
                UserName = "joyvel",
                Email = "joy@example.com",
                PhoneNumber = "08123456789",
                Firstname = "Joy",
                LastName = "Velensia",
                IdGender = "g2",
                PasswordHash = defaultPasswordHash,
                Role = "Buyer"
            },
            new MsUser
            {
                IdUser = "u2",
                UserName = "budi123",
                Email = "budi@example.com",
                PhoneNumber = "08567891234",
                Firstname = "Budi",
                LastName = "Santoso",
                IdGender = "g1",
                PasswordHash = defaultPasswordHash,
                Role = "Seller"
            }
        );

        modelBuilder.Entity<MsUserSeller>().HasData(
            new MsUserSeller
            {
                IdUserSeller = "s1",
                IdUser = "u2",
                SellerName = "BudiCraft",
                SellerDesc = "Menjual produk rajutan handmade",
                Address = "Jakarta",
                SellerCode = "SC001",
                PhoneNumber = "08567891234"
            }
        );

        modelBuilder.Entity<MsProduct>().HasData(
            new MsProduct
            {
                IdProduct = "pr1",
                IdUserSeller = "s1",
                IdCategory = "c1",
                ProductName = "Gantungan Kunci Crochet",
                ProductDesc = "Gantungan kunci lucu dari benang rajut",
                Price = 25000,
                DiscountProduct = 0,
                Qty = 10
            }
        );

        modelBuilder.Entity<TrBuyerTransaction>().HasData(
            new TrBuyerTransaction
            {
                IdBuyerTransaction = "t1",
                IdUser = "u1",
                IdPayment = "p2",
                FinalPrice = 25000,
                Rating = 5,
                RatingComment = "Produk bagus banget!"
            }
        );
        base.OnModelCreating(modelBuilder);
    }
}

