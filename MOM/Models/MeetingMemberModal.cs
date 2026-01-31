using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingMemberModal
    {
        [Key]
     
        public int MeetingMemberId { get; set; }

        [Required]
        public int MeetingId { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required(ErrorMessage ="Please Enter Valid")]
        public bool IsPresent { get; set; }

        [StringLength(250,ErrorMessage ="Please Enter Remarks")]
        public string? Remarks { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
