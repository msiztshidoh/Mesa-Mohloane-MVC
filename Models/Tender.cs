using System.Runtime.InteropServices;

namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class Tender //Tender Class
    {
        //Tender Class Fields EstimatedDays, Proposal, LineItems
        public int Id { get; set; }

        public int IncidentId { get; set; }
        public string ContractorId { get; set; } = string.Empty;

        public string Proposal { get; set; } = "";
        public int EstimatedDays { get; set; }

        // Line items
        public decimal MaterialsCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal TransportCost { get; set; }

        public decimal TotalCost => MaterialsCost + LaborCost + TransportCost;

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }

        // Navigation Properties
        public Incident? Incident { get; set; }
        public ApplicationUser? Contractor { get; set; }
    }

    //Class representing the response returned when ranking contractor tenders for an incident
    public class TenderRankingResponse
    {
        public int IncidentId { get; set; }
        // Storeing the title
        public string IncidentTitle { get; set; } = string.Empty;
        // Storing the minimum bid amount submitted among all contractors
        public decimal MinBidAmount { get; set; }
        // Storing a list of ranked tenders (ordered by score, price, or evaluation logic)
        public List<TenderRankingItem> RankedTenders { get; set; } = new();
    }

    //Class representing a single contractor tender item in a ranking list
    public class TenderRankingItem
    {
        public int TenderId { get; set; } // Unique identifier for the tender
        // Name of the contractor who submitted the tender
        public string ContractorName { get; set; } = string.Empty;
        // Average rating of the contractor (from citizen feedback)
        public double ContractorRating { get; set; }
        // Percentage of work completed on time by the contractor
        public double OnTimePercentage { get; set; }
        // Amount the contractor is bidding for the project
        public decimal BidAmount { get; set; }
        // Score calculated based on cost efficiency 
        public double CostScore { get; set; }
        // Final combined score used to rank contractors (rating + performance + cost)
        public double FinalScore { get; set; }
    }
}