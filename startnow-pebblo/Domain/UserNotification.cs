using System.ComponentModel.DataAnnotations;

namespace startnow_pebblo.Domain
{
    public class UserNotification : BaseDomainModel
    {
        [Required(ErrorMessage = "Please enter a title")]
        [StringLength(100, ErrorMessage = "Title cannot be more than 100 characters")]
        public string Title { get; set; }

        public NotifType Type { get; set; }

        [Required(ErrorMessage = "Please choose when to be notified")]
        public DateTime NotifyTime { get; set; }

        public bool IsRead { get; set; }
        public bool IsClear { get; set; }

        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; }  
    }
}