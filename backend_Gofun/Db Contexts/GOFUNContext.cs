using backend_Gofun.Model;
using Microsoft.EntityFrameworkCore;

namespace backend_Gofun.Db_Contexts
{
    public class GOFUNContext : DbContext
    {
        public GOFUNContext(DbContextOptions<GOFUNContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Lookup>().HasData(

             // Major Code => 0 (BookingStatus)
             new Lookup { Id = 1, MajorCode = 0, MinorCode = 0, Name = "Pending" },
             new Lookup { Id = 2, MajorCode = 0, MinorCode = 1, Name = "Confirmed" },
             new Lookup { Id = 3, MajorCode = 0, MinorCode = 2, Name = "Cancelled" },
             new Lookup { Id = 4, MajorCode = 0, MinorCode = 3, Name = "Completed" },


             // Major Code => 1 (ExperienceCategory )
             new Lookup { Id = 5, MajorCode = 1, MinorCode = 0, Name = "Adventure" },
             new Lookup { Id = 6, MajorCode = 1, MinorCode = 1, Name = "EcoTourism" },
             new Lookup { Id = 7, MajorCode = 1, MinorCode = 2, Name = "Culture" },
             new Lookup { Id = 8, MajorCode = 1, MinorCode = 3, Name = "Diving" },
             new Lookup { Id = 9, MajorCode = 1, MinorCode = 4, Name = "FoodAndRelax" },

            // Major Code => 2 (MoodType)
             new Lookup { Id = 10, MajorCode = 2, MinorCode = 0, Name = "Relaxed" },
             new Lookup { Id = 11, MajorCode = 2, MinorCode = 1, Name = "Adventurous " },
             new Lookup { Id = 12, MajorCode = 2, MinorCode = 2, Name = "Family" },
             new Lookup { Id = 13, MajorCode = 2, MinorCode = 3, Name = "Youth" },
             new Lookup { Id = 14, MajorCode = 2, MinorCode = 4, Name = "FoodAndRelax" },


             // Major Code => 3 (City)
             new Lookup { Id = 15, MajorCode = 3, MinorCode = 0, Name = "Amman" },
             new Lookup { Id = 16, MajorCode = 3, MinorCode = 1, Name = "Irbid" },
             new Lookup { Id = 17, MajorCode = 3, MinorCode = 2, Name = "Ajloun" },
             new Lookup { Id = 18, MajorCode = 3, MinorCode = 3, Name = "Jerash" },
             new Lookup { Id = 19, MajorCode = 3, MinorCode = 4, Name = "Aqaba" },
             new Lookup { Id = 20, MajorCode = 3, MinorCode = 5, Name = "WadiRum" },
             new Lookup { Id = 21, MajorCode = 3, MinorCode = 6, Name = "Petra" },
             new Lookup { Id = 22, MajorCode = 3, MinorCode = 7, Name = "DeadSea " }


            );


        }

        public DbSet<TripPlan> TripPlans { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Lookup> Lookups { get; set; }
    }
}

