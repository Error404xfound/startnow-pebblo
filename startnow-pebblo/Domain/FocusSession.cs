using startnow_pebblo.Data;
using System.ComponentModel.DataAnnotations;
using startnow_pebblo.Data;

namespace startnow_pebblo.Domain
{
    public class FocusSession : BaseDomainModel
    {
        [Required(ErrorMessage = "Please enter a start time")]
        public DateTime StartTime { get; set; }

        // Null while the session is still running
        public DateTime? EndTime { get; set; }

        [Required(ErrorMessage = "Please enter a goal time")]
        [Range(1, 600, ErrorMessage = "Goal time must be between 1 and 600 minutes inclusive")]
        public int GoalTime { get; set; }

        // What the timer actually recorded. This cannot be editted
        public TimeSpan OriginalDuration { get; set; }

        // What the user can edit, up to the start-to-end time frame
        public TimeSpan RecordedDuration { get; set; }

        public SessionType Status { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}