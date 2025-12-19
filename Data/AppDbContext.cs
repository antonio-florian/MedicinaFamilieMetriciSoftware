using Microsoft.EntityFrameworkCore;
using MedicinaFamilieMetrici.Models;

namespace MedicinaFamilieMetrici.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public DbSet<Pacient> Pacienti { get; set; }
        public DbSet<Reteta> Retete { get; set; }
        public DbSet<Boala> Boli { get; set; }
    }
}
