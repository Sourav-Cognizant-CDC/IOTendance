using DemoApplication.Models;

namespace DemoApplication.Services
{
    public class ShiftEvaluator
    {
        private readonly TimeSpan RequiredHours = TimeSpan.FromHours(9);
        private readonly TimeSpan WarningThreshold = TimeSpan.FromMinutes(30);

        public void Evaluate(ShiftRecord record, TimeSpan breakDuration)
        {
            var actualWork = record.Dept_Check_Out - record.Dept_Check_In - breakDuration;
            record.Total_Hours = Math.Round(actualWork.TotalHours, 2);

            if (actualWork >= RequiredHours)
                record.Status = "Green";
            else if (actualWork >= RequiredHours - WarningThreshold)
                record.Status = "Yellow";
            else
                record.Status = "Red";
        }

        public bool ShouldWarn(ShiftRecord record)
        {
            var actualWork = record.Dept_Check_Out - record.Dept_Check_In;
            return actualWork < RequiredHours - WarningThreshold;
        }
    }

}
