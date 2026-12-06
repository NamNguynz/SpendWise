using SpendWise.Backend.Models.Entities;

namespace SpendWise.Backend.Models.DTOs
{
    public sealed record TransactionDTO(
        int Id,
        string Title,
        decimal Amount,
        DateTime Date,
        string Description,
        int CategoryId,
        string? CategoryName,
        CategoryType? CategoryType
    );

    public sealed record CreateTransactionRequestDTO(
        string Title,
        decimal Amount,
        DateTime Date,
        string Description,
        int CategoryId
    );

    public sealed record UpdateTransactionRequestDTO(
        int Id,
        string Title,
        decimal Amount,
        DateTime Date,
        string Description,
        int CategoryId
    );

    public sealed class TransactionFilterRequestDTO : PageRequestDTO
    {
        public string? Keyword { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
