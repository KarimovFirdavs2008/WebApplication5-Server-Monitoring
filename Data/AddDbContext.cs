    using Microsoft.EntityFrameworkCore;
    using WebApplication5.Models;

    namespace WebApplication5.Data;

    public class AddDbContext : DbContext
    {
        public AddDbContext(DbContextOptions<AddDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<PingHost> PingHosts { get; set; }

        public DbSet<PingHistory> PingHistories { get; set; }
        
        public DbSet<TelnetHost> TelnetHosts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PingHost>()
                .HasMany(p => p.History)
                .WithOne(h => h.PingHost)
                .HasForeignKey(h => h.PingHostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }