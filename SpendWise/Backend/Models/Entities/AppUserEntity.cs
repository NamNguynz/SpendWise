using Microsoft.AspNetCore.Identity;

namespace SpendWise.Backend.Models.Entities
{
    public class AppUserEntity : IdentityUser
    {
        public string? FullName { get; set; }
        public ICollection<CategoryEntity> Categories { get; set; } = new List<CategoryEntity>();
        public ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
        public ICollection<BudgetEntity> Budgets { get; set; } = new List<BudgetEntity>();
    }
}
