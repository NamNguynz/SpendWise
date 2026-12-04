namespace SpendWise.Backend.Models.Entities
{
    public enum CategoryType
    {
        Income,
        Expense
    }

    public class CategoryEntity
    {
        public int Id { get; set; }
        public CategoryType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public AppUserEntity User { get; set; } = null!;
        public ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
        public ICollection<BudgetEntity> Budgets { get; set; } = new List<BudgetEntity>();
    }
}
