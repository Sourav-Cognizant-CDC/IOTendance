namespace DemoApplication.DTO
{
    public class ShiftRecordDTO
    {
        public int Emp_ID { get; set; }
        public string Shift { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Campus_Check_In { get; set; }
        public TimeSpan Dept_Check_In { get; set; }
        public TimeSpan Dept_Check_Out { get; set; }
        public TimeSpan Campus_Check_Out { get; set; }
    }

}
