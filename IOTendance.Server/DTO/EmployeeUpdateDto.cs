using System.ComponentModel.DataAnnotations;

namespace DemoApplication.DTO
{
   
    public class EmployeeUpdateDto
    {
        [Required]
        public string Emp_Name { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string Designation { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string Shift { get; set; }
    }

}
