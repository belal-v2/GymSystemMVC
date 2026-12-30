using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystem.MyGymDbContext
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connectionString: "Server=.;Database=GymSystem;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public  DbSet<Trainer> Trainers { get; set; }
        public  DbSet<Session> Sessions { get; set; }
        public  DbSet<Member> Members { get; set; }
        public  DbSet<MemberShip> MemberShips { get; set; }
        public  DbSet<Plan> Plans { get; set; }
    }
}
