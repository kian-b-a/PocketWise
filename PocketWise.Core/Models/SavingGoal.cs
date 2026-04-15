using System;
using System.Collections.Generic;


namespace PocketWise.Core.Models
{
    public class SavingGoal
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty; //"New laptop", "Vacation Fund", etc.
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; } = 0; // Starts at 0 and increases as the user saves towards the goal
        public DateTime? Deadline { get; set; }

        public bool AutoAllocate { get; set; } = false; // If true, the app will automatically allocate a portion of the user's savings towards this goal based on their budget percentages

        public decimal ProgressPercentage => TargetAmount == 0 ? 0 :  Math.Round(((CurrentAmount / TargetAmount) * 100), 1); // Calculates how close the user is to reaching their goal

        public virtual User? User { get; set; }
    }
}