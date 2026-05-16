namespace _2230673Mesa_Mohloane_MVC.ViewModels
{
    public class TenderViewModel
    {
        public int IncidentId { get; set; }
        // ID of the contractor submitting the tender 
        public string ContractorId { get; set; } = string.Empty;
        public string Proposal { get; set; } = string.Empty;
        public int EstimatedDays { get; set; } // Estimated number of days required to complete the work
        public decimal MaterialsCost { get; set; }
        public decimal LaborCost { get; set; }  // Cost breakdown for labor
        public decimal TransportCost { get; set; }

        // Automatically calculated total cost (sum of all cost components)
        public decimal TotalCost => MaterialsCost + LaborCost + TransportCost;
    }
}
