using display_an_invoice_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace display_an_invoice_backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Invoice>()
                .HasKey(x => x.InvoiceID);

            modelBuilder.Entity<InvoiceItem>()
                .HasKey(x => x.ItemID);

            modelBuilder.Entity<InvoiceItem>()
                .HasOne(x => x.Invoice)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.InvoiceID);
        }
    }
}