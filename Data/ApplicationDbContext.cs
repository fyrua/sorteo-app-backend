using Microsoft.EntityFrameworkCore;
using SorteoApp.Models.Entities;

namespace SorteoApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Admin> Admins { get; set; } // 👈 Agregado
    }
}
