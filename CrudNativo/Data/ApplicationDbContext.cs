using Microsoft.EntityFrameworkCore;

namespace CrudNativo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }
        //definir las tablas de la base de datos
        public DbSet<Models.Producto> Productos { get; set; }
    }
}
