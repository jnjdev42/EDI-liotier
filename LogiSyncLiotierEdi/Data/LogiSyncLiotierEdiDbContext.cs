using LogiSyncLiotierEdi.Models;
using LogiSyncLiotierEdi.Utils;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Cryptography.Xml;

namespace LogiSyncLiotierEdi.Data
{
    public class LogiSyncLiotierEdiDbContext : DbContext
    {
            public LogiSyncLiotierEdiDbContext(DbContextOptions<LogiSyncLiotierEdiDbContext> options)
            : base(options)
            {
            }

            public DbSet<Log> Logs { get; set; }
            public DbSet<Transport> Transports { get; set; }
        public DbSet<Config> Configs { get; set; }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
            {
                string userIdentity = "SYSTEM";



                var entries = ChangeTracker
                    .Entries()
                    .Where(e => (e.Entity is Entity) && (
                    e.State == EntityState.Added || e.State == EntityState.Modified));

                foreach (var entityEntry in entries)
                {
                    ((Entity)entityEntry.Entity).ModificationDateTime = DateTimeUtil.UtcNowToAppLocal();

                    if (entityEntry.State == EntityState.Added)
                    {
                        ((Entity)entityEntry.Entity).CreationDateTime = DateTimeUtil.UtcNowToAppLocal();
                    }
                }

                return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.EnableSensitiveDataLogging();
                optionsBuilder.LogTo(Console.WriteLine, LogLevel.Error);
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {/*
                modelBuilder.ApplyConfiguration(new SeedingConfiguration<Config>(Path.Combine("Data", "Seeding", "ConfigSeeding.json")));*/
            }


    }
}
