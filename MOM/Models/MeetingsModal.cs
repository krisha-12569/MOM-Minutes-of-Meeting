using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingsModal
    {
        [Key]
       
        public int MeetingId { get; set; }


        [Required(ErrorMessage ="Meeting Date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Meeting Date")]
        public DateTime MeetingDate { get; set; }

        [Required]
        public int MeetingVenueId { get; set; }

        [Required]
        public int MeetingTypeId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [StringLength(250,ErrorMessage ="Enter Valid Meeting Description")]
        [Display(Name = "Meeting Description")]
        public string? MeetingDescription { get; set; }

        [StringLength(250, ErrorMessage = "Enter Valid Document Path")]
        [Display(Name = "Document Path")]
        public string? DocumentPath { get; set; }

        [Required]
      
        public DateTime Created { get; set; }

        [Required]
        public DateTime Modified { get; set; }

        [Display(Name ="Is Cancelled")]
        public bool? IsCancelled { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{yyyy-mm-dd}")]
        [Display(Name ="Cancellation DateTime")]
        public DateTime? CancellationDateTime { get; set; }

        [StringLength(250)]
        [Display(Name ="Cancellation Reason")]
        public string? CancellationReason { get; set; }

    }
}
