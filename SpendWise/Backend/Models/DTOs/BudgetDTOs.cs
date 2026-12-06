namespace SpendWise.Backend.Models.DTOs
{
    public sealed record BudgetDTO(
        int Id,
        int CategoryId,
        string? CategoryName,
        int Month,
        int Year,
        decimal LimitAmount
    );

    public sealed record CreateBudgetRequestDTO(
        int CategoryId,
        int Month,
        int Year,
        decimal LimitAmount
    );

    public sealed record UpdateBudgetRequestDTO(
        int Id,
        int CategoryId,
        int Month,
        int Year,
        decimal LimitAmount
    );

    public sealed class BudgetFilterRequestDTO : PageRequestDTO
    {
        public int? CategoryId { get; set; }
        public int? StartMonth { get; set; }
        public int? EndMonth { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }
        public decimal? MinLimit { get; set; }
        public decimal? MaxLimit { get; set; }
    }
}
