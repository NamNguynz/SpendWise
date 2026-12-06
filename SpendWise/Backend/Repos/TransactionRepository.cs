using Microsoft.EntityFrameworkCore;
using SpendWise.Backend.Models.Entities;
using SpendWise.Infrastructure;

namespace SpendWise.Backend.Repos
{
    public interface ITransactionRepository
    {
        Task<TransactionEntity?> GetByIdAsync(int transactionId, string userId);
        Task<IReadOnlyList<TransactionEntity>> GetByUserIdAsync(string userId);
        Task<IReadOnlyList<TransactionEntity>> GetAsync(
            string userId,
            string? keyword = null,
            int? categoryId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            decimal? minAmount = null,
            decimal? maxAmount = null,
            int page = 1,
            int pageSize = 20);
        Task<int> CountAsync(
            string userId,
            string? keyword = null,
            int? categoryId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            decimal? minAmount = null,
            decimal? maxAmount = null);
        Task AddAsync(TransactionEntity transaction);
        Task UpdateAsync(TransactionEntity transaction);
        Task DeleteAsync(int transactionId, string userId);
    }

    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDBContext _db;

        public TransactionRepository(AppDBContext db)
        {
            _db = db;
        }

        public async Task<TransactionEntity?> GetByIdAsync(int transactionId, string userId)
        {
            return await _db.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);
        }

        public async Task<IReadOnlyList<TransactionEntity>> GetByUserIdAsync(string userId)
        {
            return await _db.Transactions
                .AsNoTracking()
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<TransactionEntity>> GetAsync(
            string userId,
            string? keyword = null,
            int? categoryId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            decimal? minAmount = null,
            decimal? maxAmount = null,
            int page = 1,
            int pageSize = 20)
        {
            var query = BuildQuery(userId, keyword, categoryId, startDate, endDate, minAmount, maxAmount);

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            return await query
                .AsNoTracking()
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync(
            string userId,
            string? keyword = null,
            int? categoryId = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            decimal? minAmount = null,
            decimal? maxAmount = null)
        {
            return await BuildQuery(userId, keyword, categoryId, startDate, endDate, minAmount, maxAmount).CountAsync();
        }

        public async Task AddAsync(TransactionEntity transaction)
        {
            await _db.Transactions.AddAsync(transaction);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(TransactionEntity transaction)
        {
            _db.Transactions.Update(transaction);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int transactionId, string userId)
        {
            var transaction = await _db.Transactions.FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);
            if (transaction != null)
            {
                _db.Transactions.Remove(transaction);
                await _db.SaveChangesAsync();
            }
        }

        private IQueryable<TransactionEntity> BuildQuery(
            string userId,
            string? keyword,
            int? categoryId,
            DateTime? startDate,
            DateTime? endDate,
            decimal? minAmount,
            decimal? maxAmount)
        {
            IQueryable<TransactionEntity> query = _db.Transactions.Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var trimmedKeyword = keyword.Trim();
                query = query.Where(t => t.Title.Contains(trimmedKeyword) || t.Description.Contains(trimmedKeyword));
            }
            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }
            if (startDate.HasValue)
            {
                query = query.Where(t => t.Date >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(t => t.Date <= endDate.Value);
            }
            if (minAmount.HasValue)
            {
                query = query.Where(t => t.Amount >= minAmount.Value);
            }
            if (maxAmount.HasValue)
            {
                query = query.Where(t => t.Amount <= maxAmount.Value);
            }

            return query;
        }
    }
}
