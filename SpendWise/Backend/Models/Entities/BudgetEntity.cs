namespace SpendWise.Backend.Models.Entities
{
    public class BudgetEntity
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public CategoryEntity Category { get; set; } = null!;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal LimitAmount { get; set; }
        public string UserId { get; set; } = string.Empty;
        public AppUserEntity User { get; set; } = null!;
    }
}
