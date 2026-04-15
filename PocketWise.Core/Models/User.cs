namespace PocketWise.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        //Budget percentages - 50/30/20
        //Adjustable
        public int NeedsPercentage { get; set; } = 50;
        public int WantsPercentage { get; set; } = 30;
        public int SavingsPercentage { get; set; } = 20;

        //Navigation properties
        public List<IncomeSource> IncomeSource { get; set; } = new();
        public List<Transaction> Transaction { get; set; } = new();
        public List<Budget> Budget { get; set; } = new();
        public virtual ICollection<SavingGoal> SavingGoals { get; set; } = new List<SavingGoal>();
    }
}