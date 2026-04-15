namespace PocketWise.Core.Models
{
    public enum SpendType
    {
        Need,
        Want,
        Saving
    }

    public class Budget
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public ExpenseCategory Category { get; set; }
        public SpendType SpendType { get; set; }
        public decimal MonthlyLimit { get; set; } // The maximum amount the user wants to spend in this category each month

        // Percentage of the limit at which to warn the user (e.g., 75% of the limit)
        public int WarningThreshold { get; set; } = 75; 

        public User User { get; set; } = null!;
       
    }
}