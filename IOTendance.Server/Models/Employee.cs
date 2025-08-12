using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApplication.Models
{
    public class Employee
    {
        [Key]
        [BindNever]
        public int Emp_ID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Emp_Name { get; set; }

        [MaxLength(100)]
        public string Department { get; set; }

        [MaxLength(100)]
        public string Designation { get; set; }

        [MaxLength(50)]
        public string Email { get; set; }


        [MaxLength(100)]
        public string Location { get; set; }

        [MaxLength(100)]
        public string Shift { get; set; }

        //public int Admin_ID { get; set; }
        //[ForeignKey("Admin_ID")]
        //public AdminAuthDetails AdminAuthDetails { get; set; }


        public EmployeeAuthDetails EmployeeAuthDetails { get; set; }
        public ICollection<ShiftRecord> ShiftRecords { get; set; }
    }
}
