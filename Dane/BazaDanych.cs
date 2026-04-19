using Microsoft.EntityFrameworkCore;

namespace SklepGier_prosty.Dane
{
    public class BazaDanych : DbContext
    {
        public DbSet<Uzytkownik> Uzytkownicy { get; set; }
        public DbSet<Profil> Profile { get; set; }
        public DbSet<Gra> Gry { get; set; }
        public DbSet<Zakup> Zakupy { get; set; }
        public DbSet<Wypozyczenie> Wypozyczenia { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Data Source=DESKTOP-E2DP3VT\SQLEXPRESS;" +
                 "Initial Catalog=ShopBrain;" +
                 "Integrated Security=True;" +
                 "TrustServerCertificate=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Uzytkownik>()
                .HasOne(u => u.Profil)
                .WithOne(p => p.Uzytkownik)
                .HasForeignKey<Profil>(p => p.ID_Uzytkownika);

            modelBuilder.Entity<Zakup>()
                .HasOne(z => z.Gra)
                .WithMany(g => g.Zakupy)
                .HasForeignKey(z => z.ID_Gry);

            modelBuilder.Entity<Wypozyczenie>()
                .HasOne(w => w.Gra)
                .WithMany(g => g.Wypozyczenia)
                .HasForeignKey(w => w.ID_Gry);
        }
    }
}