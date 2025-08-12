using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApplication.Models
{
    public class EmployeeAuthDetails
    {
        [Key, ForeignKey("Employee")]
        public int Emp_ID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Password { get; set; }

        //[MaxLength(50)]
        //public string Shift { get; set; }

        public Employee Employee { get; set; }

    }

}
