using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace _2230673Mesa_Mohloane_MVC.Controllers
{
    // A shared base controller that other controllers inherit from to reuse some common logic
    public abstract class BaseController : Controller
    {
        // Setting common user-related data that will be available in all views
        protected void SetLayoutData()
        {
            // Checking If the user is logged in and passes true/false to the view
            ViewBag.IsLoggedIn = User.Identity?.IsAuthenticated ?? false;
            
            // Getting the logged-in user's name from authentication claims and sending it to the view
            ViewBag.UserName = User.FindFirstValue(ClaimTypes.Name);
            
            //Getting user's role (Admin, Contractor, Citizen, Auditor.) from claims
            ViewBag.UserRole = User.FindFirstValue(ClaimTypes.Role);

            // Getting the user's ID from claims 
            ViewBag.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}