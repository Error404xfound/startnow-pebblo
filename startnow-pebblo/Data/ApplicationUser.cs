using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace startnow_pebblo.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Please enter a username")]
        [StringLength(30, ErrorMessage = "Username must be between 1 to 30 characters inclusive")]
        public string DisplayName { get; set; }

        public DateTime RegisteredDate { get; set; }
        public DateTime? LastActiveDate { get; set; }

        // For admin, this just defaults to 0. These fields are not applicable to them
        public int CurrentStreak { get; set; }
        public int StreakShieldsOwned { get; set; }
    }

}
