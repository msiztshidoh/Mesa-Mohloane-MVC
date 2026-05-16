namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class Rating //Rating Class
    {
        public int Id { get; set; }

        //Foreign Keys
        public int IncidentId { get; set; }
        public string ContractorId { get; set; } = string.Empty;
        public string CitizenId { get; set; } = string.Empty;

        //Ratings Class Fields Stars, Comment, RatedDate
        public int Stars { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime RatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public Incident? Incident { get; set; }
        public ApplicationUser? Contractor { get; set; }
        public ApplicationUser? Citizen { get; set; }
    }

    // Class representing the response returned when fetching a contractor's ratings
    public class ContractorRatingsResponse
    {
        // Stores the contractor's name
        public string ContractorName { get; set; } = string.Empty;
        // Stores the average rating (e.g., 4.5 out of 5)
        public double AverageRating { get; set; }
        // Stores the total number of ratings received
        public int TotalRatings { get; set; }
        // Stores the list of individual ratings (each review)
        public List<Rating> Ratings { get; set; } = new();
    }
}