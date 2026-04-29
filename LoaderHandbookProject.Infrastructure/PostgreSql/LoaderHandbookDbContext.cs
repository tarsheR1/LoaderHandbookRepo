using Microsoft.EntityFrameworkCore;
using LoaderHandbookProject.Domain.Entities;

namespace LoaderHandbookProject.Infrastructure.PostgreSql
{
    public class LoaderHandbookDbContext : DbContext
    {
        public LoaderHandbookDbContext(DbContextOptions<LoaderHandbookDbContext> options) : base(options) { }

        public DbSet<Loader> Loaders { get; set; }
        public DbSet<LoaderMalfunctionReport> LoaderMalfunctionReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Loader>(entity =>
            {
                entity.ToTable("Loaders");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn();
                entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Number).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Number).IsUnique();
                entity.Property(e => e.LoadCapacity).HasPrecision(10, 3);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.UpdatedTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdateBy).HasMaxLength(200);
            });

            modelBuilder.Entity<LoaderMalfunctionReport>(entity =>
            {
                entity.ToTable("LoaderMalfunctionReports");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn();
                entity.Property(e => e.LoaderId).IsRequired();
                entity.Property(e => e.MalfunctionDescription).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ProblemStartTime).IsRequired();
                entity.Property(e => e.ProblemEndTime).IsRequired(false);

                entity.HasOne<Loader>()
                    .WithMany()
                    .HasForeignKey(e => e.LoaderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
