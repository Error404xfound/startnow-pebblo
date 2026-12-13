using System.ComponentModel.DataAnnotations;
using startnow_pebblo.Data;

namespace startnow_pebblo.Domain
{
    public class TemplateTask : BaseDomainModel
    {
        [Required(ErrorMessage = "Please enter a title")]
        [StringLength(100, ErrorMessage ="Title cannot be more than 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter a description")]
        [StringLength(500, ErrorMessage = "Description cannot be more than 500 characters")]
        public string Details { get; set; }

        [Required(ErrorMessage = "Please enter a category")]
        [StringLength(50, ErrorMessage = "Category name cannot be more than 50 characters")]
        public string Category { get; set; }

        [Range(5, 500, ErrorMessage = "Please enter a coin value between 5 and 500 coins inclusive")]
        public int CoinValue { get; set; }

        [Range(1, 600, ErrorMessage = "Estimated time must be between 1 and 600 minutes inclusive")]
        public int? EstimatedTime { get; set; }

                public string? AdminId { get; set; }
                public ApplicationUser? Admin { get; set; }


    }
}
