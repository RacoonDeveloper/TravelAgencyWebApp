using Microsoft.EntityFrameworkCore;
using WebASPProject.Entities;

namespace WebASPProject.Data
{
    public class AgencyContext(DbContextOptions<AgencyContext> options) : DbContext(options)
    {
        public DbSet<Vacation> Vacations {get; set;}

        public DbSet<Country> Countries {get; set;}

        public DbSet<Location> Locations {get; set;}

        public DbSet<VacationType> VacationTypes {get; set;}

        //Method to seed data into database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<VacationType>().HasData(
                new VacationType { Id = 1, Name = "Outdor"},
                new VacationType { Id = 2, Name = "Historical"},
                new VacationType { Id = 3, Name = "Resting"},
                new VacationType { Id = 4, Name = "Mixed"}
                );

            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "Spain"},
                new Country { Id = 2, Name = "Norway" },
                new Country { Id = 3, Name = "France" },
                new Country { Id = 4, Name = "Thailand" },
                new Country { Id = 5, Name = "Argentina" }
                );

            modelBuilder.Entity<Location>().HasData(
                new Location { Id = 1, Name = "Barcelona"},
                new Location { Id = 2, Name = "Oslo"},
                new Location { Id = 3, Name = "Paris"},
                new Location { Id = 4, Name = "Phuket"},
                new Location { Id = 5, Name = "Buenos Aires"},
                new Location { Id = 6, Name = "Vestland"}
                );

            //Removing cascade deleting from database
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Vacation>()
                .HasOne(v => v.Type)
                .WithMany()
                .HasForeignKey(v => v.TypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Vacation>()
                .HasOne(v => v.Country)
                .WithMany()
                .HasForeignKey(v => v.CountryId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Vacation>()
                .HasOne(v => v.Location)
                .WithMany()
                .HasForeignKey(v => v.LocationId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Vacation>().HasData(
                new Vacation { Id = 1, CountryId = 1, LocationId = 1, TypeId = 4, Duration = 7, Price = 2000, PublishDate = new DateOnly(2026, 1 ,1) },
                new Vacation { Id = 2, CountryId = 2, LocationId = 2, TypeId = 2, Duration = 7, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) },
                new Vacation { Id = 3, CountryId = 3, LocationId = 3, TypeId = 4, Duration = 7, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) },
                new Vacation { Id = 4, CountryId = 4, LocationId = 4, TypeId = 3, Duration = 7, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) },
                new Vacation { Id = 5, CountryId = 5, LocationId = 5, TypeId = 2, Duration = 7, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) },
                new Vacation { Id = 6, CountryId = 5, LocationId = 5, TypeId = 1, Duration = 3, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) },
                new Vacation { Id = 7, CountryId = 2, LocationId = 6, TypeId = 1, Duration = 3, Price = 2000, PublishDate = new DateOnly(2026, 1, 1) }
                ); 
        }
    }
}
