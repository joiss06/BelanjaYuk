using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // nanti di sini kamu tambahkan semua tabel (DbSet)
        public DbSet<MsUser> MsUsers { get; set; }
    }
}