using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Models;

namespace RestfulAPI_WMS.Data
{
    public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : DbContext(options)
    {
        public DbSet<Products> Products { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<PurchaseOrders> PurchaseOrders { get; set; }
        public DbSet<SaleOrders> SaleOrders { get; set; }
        public DbSet<SaleOrderDetails> SaleOrderDetails { get; set; }
        public DbSet<StockTransactions> StockTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Products>().HasQueryFilter(p => p.IsActive);
            modelBuilder.Entity<Customers>().HasQueryFilter(c => c.IsActive);

            modelBuilder.Entity<StockTransactions>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).IsRequired(false);
            modelBuilder.Entity<PurchaseOrders>().HasOne(x => x.Product).WithMany(p => p.PurchaseOrders).HasForeignKey(x => x.ProductId).IsRequired(false);
            modelBuilder.Entity<SaleOrders>().HasOne(x => x.Customer).WithMany(c => c.SaleOrders).HasForeignKey(x => x.CusId).IsRequired(false);

            modelBuilder.Entity<SaleOrderDetails>()
                .HasOne(x => x.Product)
                .WithMany(p => p.SaleOrderDetails)
                .HasForeignKey(x => x.ProductId)
                .IsRequired(false);

            modelBuilder.Entity<SaleOrderDetails>()
                .HasOne(d => d.SaleOrder)
                .WithMany(h => h.SaleOrderDetails)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleOrders>().Property(p => p.Total).HasPrecision(18, 2);
            modelBuilder.Entity<SaleOrderDetails>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<SaleOrderDetails>().Property(p => p.Total).HasPrecision(18, 2);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                if (relationship.DeleteBehavior == DeleteBehavior.Cascade)
                {
                    continue;
                }

                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && (
                        e.State == EntityState.Added ||
                        e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                var entity = (BaseEntity)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.Now;
                }

                entity.UpdatedAt = DateTime.Now;
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    } 
}