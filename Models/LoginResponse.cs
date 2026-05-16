namespace _2230673Mesa_Mohloane_MVC.Models
{
    public class LoginResponse //LoginResponse Class
    {
        // Stores the unique ID of the logged-in user
        public string UserId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        // Stores the email address of the user
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        // Stores a message for example "Login successful"
        public string Message { get; set; } = string.Empty;
    }
}