using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tallandia.Models;

namespace Tallandia.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Leerling> Leerlingen { get; set; } = null!;

        public DbSet<Leraar> Leraren { get; set; } = null!;
                
        public DbSet<Auto> Autos { get; set; } = null!;

        public DbSet<Les> Lessen { get; set; } = null!;
    }
}
