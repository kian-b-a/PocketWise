namespace PocketWise.Core.Models
{
    public enum TransactionType
    {
        Expense,
        Income
    }

    public enum ExpenseCategory
    {
    //Needs
      Groceries,
      Transportation,
      Rent,
      Internet,
      Textbooks,
      Meical,
      
    //Wants- Lifesyle spending
    EatingOut,
    Entertainment,
    Clotehing,
    Subscriptions,
    Hobbies,
    personalCare,

    //Savings- Money set aside for future use
    SavingsGoal,

    //General- For transactions that don't fit into the above categories
    Other
    }

    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Today;

        public bool IsRecurring { get; set; } = false; // Indicates if the transaction is part of a recurring series
        public IncomeFreaquency? RecurringFrequency { get; set; } // If recurring, how often it occurs
        public DateTime? NextDueDate { get; set; } // For recurring transactions, when the next one is due

        public User User { get; set; } = null!;
    }
    
}