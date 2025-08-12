using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace DemoApplication.Models
{
    public class ShiftRecord
    {
        [Key]
        public int ShiftRecord_ID { get; set; }

        public int Emp_ID { get; set; }

        [ForeignKey("Emp_ID")]
        public Employee Employee { get; set; }

        [MaxLength(50)]
        public string Shift { get; set; }

        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime Date { get; set; }

        public TimeSpan Campus_Check_In { get; set; }

        public TimeSpan Dept_Check_In { get; set; }

        public TimeSpan Dept_Check_Out { get; set; }
        public TimeSpan Campus_Check_Out { get; set; } 

        [MaxLength(50)]
        public string Status { get; set; }

        public double Total_Hours { get; set; }
    }


}
