using SpendWise.Backend.Models.DTOs;
using SpendWise.Backend.Models.Entities;
using SpendWise.Backend.Repos;

namespace SpendWise.Backend.Services
{
    public interface IBudgetService
    {
        Task<Result<BudgetDTO>> GetByIdAsync(string userId, int budgetId);
        Task<Result<PagedResultDTO<BudgetDTO>>> GetPagedAsync(string userId, BudgetFilterRequestDTO request);
        Task<Result<BudgetDTO>> CreateAsync(string userId, CreateBudgetRequestDTO request);
        Task<Result<BudgetDTO>> UpdateAsync(string userId, UpdateBudgetRequestDTO request);
        Task<Result> DeleteAsync(string userId, int budgetId);
    }

    public sealed class BudgetService : IBudgetService
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITransactionRepository _transactionRepository;

        public BudgetService(IBudgetRepository budgetRepository, ICategoryRepository categoryRepository, ITransactionRepository transactionRepository)
        {
            _budgetRepository = budgetRepository;
            _categoryRepository = categoryRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<Result<BudgetDTO>> GetByIdAsync(string userId, int budgetId)
        {
            var budget = await _budgetRepository.GetByIdAsync(budgetId, userId);
            if (budget == null)
            {
                return Result<BudgetDTO>.Failure("Không tìm thấy ngân sách.");
            }

            return Result<BudgetDTO>.Success(await MapToDtoAsync(userId, budget));
        }

        public async Task<Result<PagedResultDTO<BudgetDTO>>> GetPagedAsync(string userId, BudgetFilterRequestDTO request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 20 : request.PageSize;

            var budgets = await _budgetRepository.GetAsync(userId, request.CategoryId, request.StartMonth, request.EndMonth, request.StartYear, request.EndYear, request.MinLimit, request.MaxLimit, page, pageSize);
            var totalItems = await _budgetRepository.CountAsync(userId, request.CategoryId, request.StartMonth, request.EndMonth, request.StartYear, request.EndYear, request.MinLimit, request.MaxLimit);

            var items = new List<BudgetDTO>(budgets.Count);
            foreach (var budget in budgets)
            {
                items.Add(await MapToDtoAsync(userId, budget));
            }

            var result = new PagedResultDTO<BudgetDTO> { Items = items, Page = page, PageSize = pageSize, TotalItems = totalItems };
            return Result<PagedResultDTO<BudgetDTO>>.Success(result);
        }

        public async Task<Result<BudgetDTO>> CreateAsync(string userId, CreateBudgetRequestDTO request)
        {
            var validationError = ValidateRequest(request.CategoryId, request.Month, request.Year, request.LimitAmount);
            if (validationError != null)
            {
                return Result<BudgetDTO>.Failure(validationError);
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, userId);
            if (category == null)
            {
                return Result<BudgetDTO>.Failure("Không tìm thấy danh mục.");
            }

            if (category.Type != CategoryType.Expense)
            {
                return Result<BudgetDTO>.Failure("Chỉ có thể tạo ngân sách cho danh mục chi tiêu.");
            }

            var exists = await _budgetRepository.ExistsAsync(userId, request.CategoryId, request.Month, request.Year);
            if (exists)
            {
                return Result<BudgetDTO>.Failure("Ngân sách cho danh mục và tháng này đã tồn tại.");
            }

            var budget = new BudgetEntity { UserId = userId, CategoryId = category.Id, Month = request.Month, Year = request.Year, LimitAmount = request.LimitAmount };
            await _budgetRepository.AddAsync(budget);
            budget.Category = category;

            return Result<BudgetDTO>.Success(await MapToDtoAsync(userId, budget));
        }

        public async Task<Result<BudgetDTO>> UpdateAsync(string userId, UpdateBudgetRequestDTO request)
        {
            var budget = await _budgetRepository.GetByIdAsync(request.Id, userId);
            if (budget == null)
            {
                return Result<BudgetDTO>.Failure("Không tìm thấy ngân sách.");
            }

            var validationError = ValidateRequest(request.CategoryId, request.Month, request.Year, request.LimitAmount);
            if (validationError != null)
            {
                return Result<BudgetDTO>.Failure(validationError);
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, userId);
            if (category == null)
            {
                return Result<BudgetDTO>.Failure("Không tìm thấy danh mục.");
            }

            if (category.Type != CategoryType.Expense)
            {
                return Result<BudgetDTO>.Failure("Chỉ có thể tạo ngân sách cho danh mục chi tiêu.");
            }

            var exists = await _budgetRepository.ExistsAsync(userId, request.CategoryId, request.Month, request.Year, request.Id);
            if (exists)
            {
                return Result<BudgetDTO>.Failure("Ngân sách cho danh mục và tháng này đã tồn tại.");
            }

            budget.CategoryId = category.Id;
            budget.Category = category;
            budget.Month = request.Month;
            budget.Year = request.Year;
            budget.LimitAmount = request.LimitAmount;

            await _budgetRepository.UpdateAsync(budget);
            return Result<BudgetDTO>.Success(await MapToDtoAsync(userId, budget));
        }

        public async Task<Result> DeleteAsync(string userId, int budgetId)
        {
            var budget = await _budgetRepository.GetByIdAsync(budgetId, userId);
            if (budget == null)
            {
                return Result.Failure("Không tìm thấy ngân sách.");
            }

            await _budgetRepository.DeleteAsync(budgetId, userId);
            return Result.Success();
        }

        private async Task<BudgetDTO> MapToDtoAsync(string userId, BudgetEntity budget)
        {
            var spentAmount = await _transactionRepository.GetTotalSpentAsync(userId, budget.CategoryId, budget.Month, budget.Year);
            return MapToDto(budget, spentAmount);
        }

        private static BudgetDTO MapToDto(BudgetEntity budget, decimal spentAmount) => new(budget.Id, budget.CategoryId, budget.Category?.Name, budget.Month, budget.Year, budget.LimitAmount, spentAmount, budget.LimitAmount - spentAmount);

        private static string? ValidateRequest(int categoryId, int month, int year, decimal limitAmount)
        {
            if (categoryId <= 0)
            {
                return "Vui lòng chọn danh mục.";
            }

            if (month < 1 || month > 12)
            {
                return "Tháng phải từ 1 đến 12.";
            }

            if (limitAmount <= 0)
            {
                return "Hạn mức phải lớn hơn 0.";
            }

            return null;
        }
    }
}
