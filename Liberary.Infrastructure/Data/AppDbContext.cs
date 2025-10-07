//using Microsoft.EntityFrameworkCore;
using Liberary.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace Liberary.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Book> books { get; set; }

    }
}
