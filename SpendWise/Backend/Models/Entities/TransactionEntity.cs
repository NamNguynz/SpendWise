namespace SpendWise.Backend.Models.Entities
{
    public class TransactionEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public CategoryEntity Category { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public AppUserEntity User { get; set; } = null!;
    }
}
