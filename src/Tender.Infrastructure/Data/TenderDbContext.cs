using Microsoft.EntityFrameworkCore;
using Tender.Core.Tenders;

namespace Tender.Infrastructure.Data;

/// <summary>The app's connection to the database. Each DbSet is one table.</summary>
public class TenderDbContext(DbContextOptions<TenderDbContext> options) : DbContext(options)
{
    public DbSet<TenderDocument> Tenders => Set<TenderDocument>();

    public DbSet<TenderPage> TenderPages => Set<TenderPage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TenderDocument>(tender =>
        {
            tender.Property(t => t.FileName).HasMaxLength(260);
            tender.HasMany(t => t.Pages)
                .WithOne()
                .HasForeignKey(p => p.TenderDocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // A tender can't have the same page twice.
        modelBuilder.Entity<TenderPage>()
            .HasIndex(p => new { p.TenderDocumentId, p.PageNumber })
            .IsUnique();
    }
}
