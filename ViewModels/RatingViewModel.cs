namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class RatingViewModel
    {
        public int Stars { get; set; }  // Number of stars given by the user for instance 1 to 5
        public string Comment { get; set; } = string.Empty; public DateTime RatedAt { get; set; }
        // Name of the citizen who submitted the rating
        public string CitizenName { get; set; } = string.Empty;
    }
}