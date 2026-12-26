namespace Tender.Core.Tenders;

/// <summary>The text of a single page of a tender.</summary>
public class TenderPage
{
    public Guid Id { get; set; }

    public Guid TenderDocumentId { get; set; }

    /// <summary>Page number as shown in a PDF reader, starting at 1.</summary>
    public int PageNumber { get; set; }

    /// <summary>Text exactly as it came out of the PDF. Kept so every repair can be traced.</summary>
    public required string RawText { get; set; }

    /// <summary>Text after the Arabic repair. This is what people read and search.</summary>
    public required string CleanText { get; set; }
}
