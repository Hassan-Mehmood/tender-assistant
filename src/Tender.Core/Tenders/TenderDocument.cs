namespace Tender.Core.Tenders;

/// <summary>One uploaded tender booklet (كراسة الشروط والمواصفات).</summary>
public class TenderDocument
{
    public Guid Id { get; set; }

    public required string FileName { get; set; }

    public long FileSizeBytes { get; set; }

    public int PageCount { get; set; }

    /// <summary>
    /// Date printed on the booklet, when known. It decides which version of the procurement law applies.
    /// </summary>
    public DateOnly? IssueDate { get; set; }

    public DateTimeOffset UploadedAt { get; set; }

    public List<TenderPage> Pages { get; set; } = [];
}
