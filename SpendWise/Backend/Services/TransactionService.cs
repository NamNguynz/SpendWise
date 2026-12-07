using SpendWise.Backend.Models.DTOs;
using SpendWise.Backend.Models.Entities;
using SpendWise.Backend.Repos;

namespace SpendWise.Backend.Services
{
    public interface ITransactionService
    {
        Task<Result<TransactionDTO>> GetByIdAsync(string userId, int transactionId);
        Task<Result<PagedResultDTO<TransactionDTO>>> GetPagedAsync(string userId, TransactionFilterRequestDTO request);
        Task<Result<TransactionDTO>> CreateAsync(string userId, CreateTransactionRequestDTO request);
        Task<Result<TransactionDTO>> UpdateAsync(string userId, UpdateTransactionRequestDTO request);
        Task<Result> DeleteAsync(string userId, int transactionId);
    }

    public sealed class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICategoryRepository _categoryRepository;

        public TransactionService(ITransactionRepository transactionRepository, ICategoryRepository categoryRepository)
        {
            _transactionRepository = transactionRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<TransactionDTO>> GetByIdAsync(string userId, int transactionId)
        {
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, userId);
            if (transaction == null)
            {
                return Result<TransactionDTO>.Failure("Không tìm thấy giao dịch.");
            }

            return Result<TransactionDTO>.Success(MapToDto(transaction));
        }

        public async Task<Result<PagedResultDTO<TransactionDTO>>> GetPagedAsync(string userId, TransactionFilterRequestDTO request)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 20 : request.PageSize;

            var items = await _transactionRepository.GetAsync(userId, request.Keyword, request.CategoryId, request.StartDate, request.EndDate, request.MinAmount, request.MaxAmount, page, pageSize);
            var totalItems = await _transactionRepository.CountAsync(userId, request.Keyword, request.CategoryId, request.StartDate, request.EndDate, request.MinAmount, request.MaxAmount);

            var result = new PagedResultDTO<TransactionDTO> { Items = items.Select(MapToDto).ToList(), Page = page, PageSize = pageSize, TotalItems = totalItems };
            return Result<PagedResultDTO<TransactionDTO>>.Success(result);
        }

        public async Task<Result<TransactionDTO>> CreateAsync(string userId, CreateTransactionRequestDTO request)
        {
            var validationError = ValidateRequest(request.Title, request.Amount, request.Date, request.Description);
            if (validationError != null)
            {
                return Result<TransactionDTO>.Failure(validationError);
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, userId);
            if (category == null)
            {
                return Result<TransactionDTO>.Failure("Không tìm thấy danh mục.");
            }

            var transaction = new TransactionEntity { Title = request.Title.Trim(), Amount = request.Amount, Date = request.Date, Description = request.Description?.Trim() ?? string.Empty, CategoryId = category.Id, UserId = userId };
            await _transactionRepository.AddAsync(transaction);
            transaction.Category = category;

            return Result<TransactionDTO>.Success(MapToDto(transaction));
        }

        public async Task<Result<TransactionDTO>> UpdateAsync(string userId, UpdateTransactionRequestDTO request)
        {
            var transaction = await _transactionRepository.GetByIdAsync(request.Id, userId);
            if (transaction == null)
            {
                return Result<TransactionDTO>.Failure("Không tìm thấy giao dịch.");
            }

            var validationError = ValidateRequest(request.Title, request.Amount, request.Date, request.Description);
            if (validationError != null)
            {
                return Result<TransactionDTO>.Failure(validationError);
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, userId);
            if (category == null)
            {
                return Result<TransactionDTO>.Failure("Không tìm thấy danh mục.");
            }

            transaction.Title = request.Title.Trim();
            transaction.Amount = request.Amount;
            transaction.Date = request.Date;
            transaction.Description = request.Description?.Trim() ?? string.Empty;
            transaction.CategoryId = category.Id;
            transaction.Category = category;

            await _transactionRepository.UpdateAsync(transaction);
            return Result<TransactionDTO>.Success(MapToDto(transaction));
        }

        public async Task<Result> DeleteAsync(string userId, int transactionId)
        {
            var transaction = await _transactionRepository.GetByIdAsync(transactionId, userId);
            if (transaction == null)
            {
                return Result.Failure("Không tìm thấy giao dịch.");
            }

            await _transactionRepository.DeleteAsync(transactionId, userId);
            return Result.Success();
        }

        private static string? ValidateRequest(string title, decimal amount, DateTime date, string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "Vui lòng nhập tiêu đề.";
            }

            if (title.Trim().Length > 100)
            {
                return "Tiêu đề không được vượt quá 100 ký tự.";
            }

            if (amount <= 0)
            {
                return "Số tiền phải lớn hơn 0.";
            }

            if (date == default)
            {
                return "Vui lòng chọn ngày.";
            }

            if ((description ?? string.Empty).Length > 500)
            {
                return "Mô tả không được vượt quá 500 ký tự.";
            }

            return null;
        }

        private static TransactionDTO MapToDto(TransactionEntity transaction) => new(transaction.Id, transaction.Title, transaction.Amount, transaction.Date, transaction.Description, transaction.CategoryId, transaction.Category?.Name, transaction.Category?.Type);
    }
}
