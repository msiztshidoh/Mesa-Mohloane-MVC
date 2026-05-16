namespace _2230673Mesa_Mohloane_MVC.ViewModels
{
    // ViewModel Class used to capture incident data
    public class CreateIncidentViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // The physical location 
        public string Location { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public int CitizenId { get; set; }  // The ID of the citizen reporting the incident 
    }
}
