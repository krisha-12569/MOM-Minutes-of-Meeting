using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingTypeModal
    {
        [Key]

        public int MeetingTypeId { get; set; }

        [Required]
        [StringLength(100,ErrorMessage ="Please Enter Valid Meeting Name")]
        [Display(Name ="Meeting Type Name")]
        public string MeetingTypeName { get; set; }

        [Required]
        [StringLength(100,ErrorMessage ="Enter Valid Remarks")]
        public string Remarks { get; set; }

        [Required]
      
        public DateTime Created { get; set; }

        [Required]
     
        public DateTime Modified { get; set; }
    }
}
