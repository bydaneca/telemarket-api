using Microsoft.EntityFrameworkCore;
using TelemarketAPI.Models;

namespace TelemarketAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CallRecord> Calls { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
    }
}
