using System.ComponentModel.DataAnnotations;

namespace startnow_pebblo.Domain
{
    public class TemplateSubtask : BaseDomainModel
    {
        [Required(ErrorMessage = "Please enter a title")]
        [StringLength(100, ErrorMessage = "Title cannot be more than 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter the subtask's microcopy")]
        [StringLength(100, ErrorMessage = "Microcopy cannot be more than 100 characters")]
        public string Microcopy { get; set; }

        public int OrderNo { get; set; }
        public int TemplateTaskId { get; set; }
    }
}
