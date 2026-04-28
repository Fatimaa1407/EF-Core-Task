using Microsoft.EntityFrameworkCore;

namespace LiquorShop.DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<Models.Slider> Sliders { get; set; }
        public DbSet<Models.Product> Products { get; set; }
    }
}
