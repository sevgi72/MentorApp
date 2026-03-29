using Mentorapp.Models;
using Microsoft.EntityFrameworkCore;

namespace Mentorapp.Data
{
    public class MentorappDbContext :DbContext
    {
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Pricing> Pricings { get; set; }
        public MentorappDbContext(DbContextOptions<MentorappDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PricingServices>()
                .HasKey(ps => new { ps.PricingId, ps.ServiceId });
            modelBuilder.Entity<Pricing>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            base.OnModelCreating(modelBuilder);
        }
    }
}
