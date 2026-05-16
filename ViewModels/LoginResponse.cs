namespace _2230673Mesa_Mohloane_MVC.ViewModels
{
    public class LoginResponse
    {
        public int UserId { get; set; }  // Unique identifier of the user
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;  // Email address of the user
        public string Message { get; set; } = string.Empty; // Message returned after successful login
    }
}
