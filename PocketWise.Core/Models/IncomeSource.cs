namespace PocketWise.Core.Models
{
    // Represents a source of income for a user
    public enum IncomeFreaquency
    {
        Weekly,
        Montly,
        Yearly,
        Irregular //e.g. freelance work 
    }

    public class IncomeSource
    {
        public int Id { get; set; }
        public int UserId { get; set; } 

        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public IncomeFreaquency Frequency { get; set; }
        public bool IsReliable { get; set; } = true; // Indicates if the income is consistent or variable

        public DateTime StartDate { get; set; } = DateTime.Today; // When the income source started
        public DateTime? EndDate { get; set; } // Optional end date for temporary income sources

        //Allows irregular income to be split using a custom percentage instead of the default 50/30/20 split
        public bool HasCustomBugetSplit { get; set; } = false; 
        public int? IrregularNeedsPercent { get; set; }
        public int? IrregularWantsPercent { get; set; }
        public int? IrregularSavingsPercent { get; set; }

        public decimal? ExpectedAmount { get; set; } // For irregular income, an estimate of the amount expected in the next period

        public User User { get; set; } = null!;
    }
}