namespace _2230673Mesa_Mohloane_MVC.Models
{
    // ViewModel used for handling and displaying error information in the UI
    public class ErrorViewModel
    {
        // Stores the unique ID of the current request (used for debugging)
        public string? RequestId { get; set; }

        // Returns true if RequestId is NOT null or empty
        // Used to decide whether to display the RequestId on the error page
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
