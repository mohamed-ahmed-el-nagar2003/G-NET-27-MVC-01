using GymMangement.Configrations;
using GymMangement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.DbContexts
{
    public class GymDbContext : DbContext

    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        //{
        //    optionsBuilder.UseSqlServer(
        //     "Server=.;Database=GymManagementDb;Trusted_Connection=True;TrustServerCertificate=True");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new PlanConfigration());
        }
        public DbSet<Plan> plans { get; set; }
    }
}
