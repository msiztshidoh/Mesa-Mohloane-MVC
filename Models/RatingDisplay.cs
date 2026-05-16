namespace _2230673Mesa_Mohloane_MVC.Models
{
    //Class used to display rating information
    public class RatingDisplay
    {
        // Storing the title of the related incident
        public string IncidentTitle { get; set; } = string.Empty;
        // Storing the contractor's name
        public string ContractorName { get; set; } = string.Empty;
        // Storing the rating value for example 1 to 5 stars
        public int Stars { get; set; }
        // Storing the comment provided by the user
        public string Comment { get; set; } = string.Empty;
        // Storing the date and time when the rating was submitted
        public DateTime RatedAt { get; set; }
    }
}


