namespace _2230673Mesa_Mohloane_MVC.Models.ViewModels
{
    public class RegisterViewModel
    {
        // Full name of the user registering for an account
        public string FullName { get; set; } = string.Empty;

        // Email address used for login and communication
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Confirmation of the password to ensure it matches
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}