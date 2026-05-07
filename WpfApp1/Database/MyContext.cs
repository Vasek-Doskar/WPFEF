using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1.Database
{
    public class MyContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public MyContext() : base()
        {
            Database.EnsureCreated(); // vytvoří Databázi - soubor .sqlite
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite("Data Source = MyDB.sqlite");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // jednoduchý DATA SEED
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Honza", Surname = "Stránský", Age = 16, AddressId = 1 },
                new Student { Id = 2, Name = "Vašek", Surname = "Doškář", Age = 15, AddressId = 2 }
                );

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Address)
                .WithOne()
                .HasForeignKey<Student>(s => s.AddressId)
                .OnDelete(DeleteBehavior.Cascade);
              

            modelBuilder.Entity<Address>().HasData(
                new Address { Id =2, Street= "FerkoStraßße", Number=67},
                new Address { Id =1, Street= "Falešná", Number=123}
                );
        }
    }
}
