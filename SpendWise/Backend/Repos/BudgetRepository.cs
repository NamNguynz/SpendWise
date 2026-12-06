using Microsoft.EntityFrameworkCore;
using SpendWise.Backend.Models.Entities;
using SpendWise.Infrastructure;

namespace SpendWise.Backend.Repos
{
    public interface IBudgetRepository
    {
        Task<BudgetEntity?> GetByIdAsync(int budgetId, string userId);
        Task<IReadOnlyList<BudgetEntity>> GetByUserIdAsync(string userId);
        Task<IReadOnlyList<BudgetEntity>> GetAsync(string userId, int? categoryId = null, int? startMonth = null, int? endMonth = null, int? startYear = null, int? endYear = null, decimal? minLimit = null, decimal? maxLimit = null, int page = 1, int pageSize = 20);
        Task<int> CountAsync(string userId, int? categoryId = null, int? startMonth = null, int? endMonth = null, int? startYear = null, int? endYear = null, decimal? minLimit = null, decimal? maxLimit = null);
        Task<bool> ExistsAsync(string userId, int categoryId, int month, int year, int? excludeBudgetId = null);
        Task AddAsync(BudgetEntity budget);
        Task UpdateAsync(BudgetEntity budget);
        Task DeleteAsync(int budgetId, string userId);
    }

    public class BudgetRepository : IBudgetRepository
    {
        private readonly AppDBContext _db;

        public BudgetRepository(AppDBContext db)
        {
            _db = db;
        }

        public async Task<BudgetEntity?> GetByIdAsync(int budgetId, string userId)
        {
            return await _db.Budgets.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);
        }

        public async Task<IReadOnlyList<BudgetEntity>> GetByUserIdAsync(string userId)
        {
            return await _db.Budgets.AsNoTracking().Include(b => b.Category).Where(b => b.UserId == userId).OrderByDescending(b => b.Year).ThenByDescending(b => b.Month).ToListAsync();
        }

        public async Task<IReadOnlyList<BudgetEntity>> GetAsync(string userId, int? categoryId = null, int? startMonth = null, int? endMonth = null, int? startYear = null, int? endYear = null, decimal? minLimit = null, decimal? maxLimit = null, int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            return await BuildQuery(userId, categoryId, startMonth, endMonth, startYear, endYear, minLimit, maxLimit).AsNoTracking().Include(b => b.Category).OrderByDescending(b => b.Year).ThenByDescending(b => b.Month).ThenByDescending(b => b.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<int> CountAsync(string userId, int? categoryId = null, int? startMonth = null, int? endMonth = null, int? startYear = null, int? endYear = null, decimal? minLimit = null, decimal? maxLimit = null)
        {
            return await BuildQuery(userId, categoryId, startMonth, endMonth, startYear, endYear, minLimit, maxLimit).CountAsync();
        }

        public async Task<bool> ExistsAsync(string userId, int categoryId, int month, int year, int? excludeBudgetId = null)
        {
            return await _db.Budgets.AnyAsync(b => b.UserId == userId && b.CategoryId == categoryId && b.Month == month && b.Year == year && (!excludeBudgetId.HasValue || b.Id != excludeBudgetId.Value));
        }

        public async Task AddAsync(BudgetEntity budget)
        {
            await _db.Budgets.AddAsync(budget);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(BudgetEntity budget)
        {
            _db.Budgets.Update(budget);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int budgetId, string userId)
        {
            var budget = await _db.Budgets.FirstOrDefaultAsync(b => b.Id == budgetId && b.UserId == userId);
            if (budget != null)
            {
                _db.Budgets.Remove(budget);
                await _db.SaveChangesAsync();
            }
        }

        private IQueryable<BudgetEntity> BuildQuery(string userId, int? categoryId, int? startMonth, int? endMonth, int? startYear, int? endYear, decimal? minLimit, decimal? maxLimit)
        {
            IQueryable<BudgetEntity> query = _db.Budgets.Where(b => b.UserId == userId);

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }
            if (startMonth.HasValue)
            {
                query = query.Where(b => b.Month >= startMonth.Value);
            }
            if (endMonth.HasValue)
            {
                query = query.Where(b => b.Month <= endMonth.Value);
            }
            if (startYear.HasValue)
            {
                query = query.Where(b => b.Year >= startYear.Value);
            }
            if (endYear.HasValue)
            {
                query = query.Where(b => b.Year <= endYear.Value);
            }
            if (minLimit.HasValue)
            {
                query = query.Where(b => b.LimitAmount >= minLimit.Value);
            }
            if (maxLimit.HasValue)
            {
                query = query.Where(b => b.LimitAmount <= maxLimit.Value);
            }

            return query;
        }
    }
}
