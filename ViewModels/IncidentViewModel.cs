namespace _2230673Mesa_Mohloane_MVC.ViewModels
{
    // ViewModel Class used to display incident data
    public class IncidentViewModel
    {
        public int Id { get; set; } // Unique identifier of the incident
        public string Title { get; set; } = string.Empty;
        
        // Detailed description of the incident
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;

        // Current status of the incident for example Reported, Verified, Assigned, Completed
        public string Status { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; }
        public string CitizenName { get; set; } = string.Empty;
        public string ContractorName { get; set; } = string.Empty;
    }
}
