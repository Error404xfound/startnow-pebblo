using startnow_pebblo.Data;
using System.ComponentModel.DataAnnotations;
using startnow_pebblo.Data;

namespace startnow_pebblo.Domain
{
    public class TaskList : BaseDomainModel
    {
        [Required(ErrorMessage = "Please enter a list title")]
        [StringLength(50, ErrorMessage = "Title cannot be more than 50 characters")]
        public string Title { get; set; } 

        public int SortOrder { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}