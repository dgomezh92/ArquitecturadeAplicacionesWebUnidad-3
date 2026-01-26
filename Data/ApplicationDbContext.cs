using Microsoft.EntityFrameworkCore;
using GraphQLPoligran.Models;

namespace GraphQLPoligran.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; } = null!;
    }
}
