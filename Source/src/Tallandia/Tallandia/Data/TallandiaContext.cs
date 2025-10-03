using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tallandia.Models;

namespace Tallandia.Data
{
    public class TallandiaContext : DbContext
    {
        public TallandiaContext (DbContextOptions<TallandiaContext> options)
            : base(options)
        {
        }

        public DbSet<Tallandia.Models.Auto> Auto { get; set; } = default!;
    }
}
