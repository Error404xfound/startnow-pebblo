using Microsoft.AspNetCore.Identity;

namespace startnow_pebblo.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public DateTime RegisteredDate { get; set; }
    }

}
