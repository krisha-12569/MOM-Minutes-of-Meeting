using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class MeetingVenueModal
    {

        [Key]
      
        public int MeetingVenueId { get; set; }

        [Required]
        [StringLength(100,ErrorMessage ="Please Enter Valid Meeting Venue")]
        [Display(Name ="Meeting Venue Name")]
        public string MeetingVenueName { get; set; }

        [Required]
     
        public DateTime Created { get; set; }

        [Required]
        
        public DateTime Modified { get; set; }
    }
}
