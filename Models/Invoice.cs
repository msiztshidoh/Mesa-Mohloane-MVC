using _2230673Mesa_Mohloane_MVC.Models;

public class Invoice //Invoice Class
{
    //Invoice Class Fields LineItems, TotalAmount
    public int Id { get; set; }
    public int TenderId { get; set; }
    public Tender? Tender { get; set; }

    // Line items
    public decimal MaterialsCost { get; set; }
    public decimal LaborCost { get; set; }
    public decimal TransportCost { get; set; }

    // Total (must equal MaterialsCost + LaborCost + TransportCost)
    public decimal TotalAmount { get; set; }

    public decimal OriginalQuoteAmount { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? DisbursedAt { get; set; }
    public bool AdminApproved { get; set; }
    public string Status { get; set; } = "Pending";

    // Calculated property for deviation
    public decimal DeviationPercentage => OriginalQuoteAmount > 0
        ? ((TotalAmount - OriginalQuoteAmount) / OriginalQuoteAmount) * 100
        : 0;

    public bool IsDeviated => Math.Abs(DeviationPercentage) > 10;

    // Navigation
    public Payment? Payment { get; set; }
}