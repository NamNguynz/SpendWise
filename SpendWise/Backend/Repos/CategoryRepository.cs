using Microsoft.EntityFrameworkCore;
using SpendWise.Backend.Models.Entities;
using SpendWise.Infrastructure;

namespace SpendWise.Backend.Repos
{
    public interface ICategoryRepository
    {
        Task<CategoryEntity?> GetByIdAsync(int categoryId, string userId);
        Task<IReadOnlyList<CategoryEntity>> GetByUserIdAsync(string userId);
        Task<bool> CategoryExistsAsync(int categoryId, string userId, string name, CategoryType type);
        Task<bool> HasRelatedDataAsync(int categoryId, string userId);
        Task AddAsync(CategoryEntity category);
        Task UpdateAsync(CategoryEntity category);
        Task DeleteAsync(int categoryId, string userId);
    }
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDBContext _db;

        public CategoryRepository(AppDBContext db)
        {
            _db = db;
        }

        public async Task<CategoryEntity?> GetByIdAsync(int categoryId, string userId)
        {
            return await _db.Categories.FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId);
        }

        public async Task<IReadOnlyList<CategoryEntity>> GetByUserIdAsync(string userId)
        {
            return await _db.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ThenBy(c => c.Type).ToListAsync();
        }

        public async Task<bool> CategoryExistsAsync(int categoryId, string userId, string name, CategoryType type)
        {
            var normalizedName = name.Trim().ToLower();
            return await _db.Categories.AnyAsync(c =>
                c.Id != categoryId &&
                c.UserId == userId &&
                c.Name.ToLower() == normalizedName &&
                c.Type == type);
        }

        public async Task<bool> HasRelatedDataAsync(int categoryId, string userId)
        {
            var hasTransactions = await _db.Transactions.AnyAsync(c => c.UserId == userId && c.CategoryId == categoryId);
            var hasBudgets = await _db.Budgets.AnyAsync(c => c.UserId == userId && c.CategoryId == categoryId);
            return hasTransactions || hasBudgets;
        }

        public async Task AddAsync(CategoryEntity category)
        {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(CategoryEntity category)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int categoryId, string userId)
        {
            var category = await GetByIdAsync(categoryId, userId);
            if (category != null)
            {
                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
            }
        }
    }
}
