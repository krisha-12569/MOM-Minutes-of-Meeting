using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MOM.Models
{
    public class DepartmentModal
    {
        
        [Key]
      
        public int DepartmentId { get; set; }

        [Required(ErrorMessage ="Department Name is required")]
        [StringLength(100,ErrorMessage ="Please Enter Valid Department Name")]
        [Display(Name ="Department Name")]
        public string DepartmentName { get; set; }

        [Required]
        public DateTime Created { get; set; }

        [Required]
        public DateTime Modified { get; set; }
    }
} 