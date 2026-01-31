using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace MOM.Models
{
    public class StaffModal
    {
        [Key]
       
        public int StaffId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(50,ErrorMessage ="Please Enter Valid Staff Name")]
        [Display(Name ="Staff Name")]
        public string StaffName { get; set; }

        [Required]
        [MinLength(10)]
        [StringLength(20, ErrorMessage = "Please Enter Valid Mobile Number")]
        [Display(Name ="Mobile No.")]
        public string MobileNo { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Please Enter Valid Email Address")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage ="Please Enter Valid Email Address")]
        [Display(Name="Email Address")]
        public string EmailAddress { get; set; }

        [StringLength(250, ErrorMessage = "Please Enter Valid Remarks")]
        public string? Remarks { get; set; }

        [Required]
      
        public DateTime Created { get; set; }

        [Required]
      
        public DateTime Modified { get; set; }
    }
}
