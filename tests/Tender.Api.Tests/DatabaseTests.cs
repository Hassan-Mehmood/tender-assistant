using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tender.Core.Tenders;
using Tender.Infrastructure.Data;

namespace Tender.Api.Tests;

/// <summary>
/// These tests need the local SQL Server (docker compose up -d).
/// Each test uses its own temporary database, so your real data is never touched.
/// </summary>
public class DatabaseTests(WebApplicationFactory<Program> app)
    : IClassFixture<WebApplicationFactory<Program>>, IAsyncLifetime
{
    private TenderDbContext _db = null!;
    private DbContextOptions<TenderDbContext> _options = null!;

    public async Task InitializeAsync()
    {
        var configured = app.Services.GetRequiredService<IConfiguration>().GetConnectionString("TenderDb");
        var temporary = new SqlConnectionStringBuilder(configured)
        {
            InitialCatalog = $"TenderAssistant_Test_{Guid.NewGuid():N}",
        };

        _options = new DbContextOptionsBuilder<TenderDbContext>()
            .UseSqlServer(temporary.ConnectionString)
            .Options;
        _db = new TenderDbContext(_options);
        await _db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _db.Database.EnsureDeletedAsync();
        await _db.DisposeAsync();
    }

    [Fact]
    public async Task Arabic_text_is_stored_without_changes()
    {
        const string arabic = "كراسة الشروط والمواصفات - رقم الإصدار: ١٤٤٧ (IT-2026)";
        _db.Tenders.Add(NewTender(new TenderPage { PageNumber = 1, RawText = arabic, CleanText = arabic }));
        await _db.SaveChangesAsync();

        // A second connection proves the text really came from the database.
        await using var fresh = new TenderDbContext(_options);
        var page = await fresh.TenderPages.SingleAsync();

        Assert.Equal(arabic, page.CleanText);
    }

    [Fact]
    public async Task The_same_page_cannot_be_saved_twice()
    {
        _db.Tenders.Add(NewTender(
            new TenderPage { PageNumber = 1, RawText = "a", CleanText = "a" },
            new TenderPage { PageNumber = 1, RawText = "b", CleanText = "b" }));

        await Assert.ThrowsAsync<DbUpdateException>(() => _db.SaveChangesAsync());
    }

    [Fact]
    public async Task Health_check_reaches_the_database()
    {
        var response = await app.CreateClient().GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    private static TenderDocument NewTender(params TenderPage[] pages) => new()
    {
        FileName = "كراسة.pdf",
        FileSizeBytes = 1024,
        PageCount = pages.Length,
        UploadedAt = DateTimeOffset.UtcNow,
        Pages = [.. pages],
    };
}
