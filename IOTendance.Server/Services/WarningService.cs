using DemoApplication.Models;

namespace DemoApplication.Services
{
    public class WarningService
    {
        private readonly ShiftEvaluator _evaluator;

        public WarningService(ShiftEvaluator evaluator)
        {
            _evaluator = evaluator;
        }

        public void HandleWarning(ShiftRecord record, TimeSpan breakDuration)
        {
            _evaluator.Evaluate(record, breakDuration);

            if (record.Status == "Yellow")
            {
                TriggerWarning(record);
            }
            else if (record.Status == "Red")
            {
                TriggerAlert(record);
            }
        }

        private void TriggerWarning(ShiftRecord record)
        {
            Console.WriteLine($"⚠️ Warning: {record.Emp_ID} is approaching insufficient hours.");
        }

        private void TriggerAlert(ShiftRecord record)
        {
            Console.WriteLine($"🚨 Alert: {record.Emp_ID} has insufficient hours.");
        }
    }
}
