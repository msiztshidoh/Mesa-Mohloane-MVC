namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class EmailNotification //EmailNotification Class
    {
        //EmailNotification Class Fields Subject, Body, Type
        public int Id { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string RecipientName { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        public int? RelatedIncidentId { get; set; }
        public string? RelatedUserId { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;

        // Navigation properties
        public Incident? Incident { get; set; }
        public ApplicationUser? User { get; set; }
    }
}