namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class FlaggedInvoice //FlaggedInvoice Class
    {
        //FlaggedInvoice Class Fields OriginalAmount, Status
        public int Id { get; set; }
        public string IncidentTitle { get; set; } = string.Empty;
        public string ContractorName { get; set; } = string.Empty;
        public decimal OriginalQuote { get; set; }
        public decimal FinalAmount { get; set; }
        public decimal DeviationAmount { get; set; }
        public double DeviationPercentage { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}