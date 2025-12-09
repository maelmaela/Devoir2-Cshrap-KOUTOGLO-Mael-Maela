using Devoir2.Models;
using Microsoft.EntityFrameworkCore;

namespace Devoir2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Compte> Comptes { get; set; } = default!;
        public DbSet<Transaction> Transactions { get; set; } = default!;
    }
}
