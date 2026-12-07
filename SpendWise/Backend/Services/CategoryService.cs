using SpendWise.Backend.Models.DTOs;
using SpendWise.Backend.Models.Entities;
using SpendWise.Backend.Repos;

namespace SpendWise.Backend.Services
{
    public interface ICategoryService
    {
        Task<Result<IReadOnlyList<CategoryDTO>>> GetByUserAsync(string userId);
        Task<Result<CategoryDTO>> GetByIdAsync(string userId, int categoryId);
        Task<Result<CategoryDTO>> CreateAsync(string userId, CreateCategoryRequestDTO request);
        Task<Result<CategoryDTO>> UpdateAsync(string userId, UpdateCategoryRequestDTO request);
        Task<Result> DeleteAsync(string userId, int categoryId);
    }

    public sealed class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<IReadOnlyList<CategoryDTO>>> GetByUserAsync(string userId)
        {
            var categories = await _categoryRepository.GetByUserIdAsync(userId);
            var items = categories.Select(MapToDto).ToList();
            return Result<IReadOnlyList<CategoryDTO>>.Success(items);
        }

        public async Task<Result<CategoryDTO>> GetByIdAsync(string userId, int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId, userId);
            if (category == null)
            {
                return Result<CategoryDTO>.Failure("Không tìm thấy danh mục.");
            }

            return Result<CategoryDTO>.Success(MapToDto(category));
        }

        public async Task<Result<CategoryDTO>> CreateAsync(string userId, CreateCategoryRequestDTO request)
        {
            var name = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                return Result<CategoryDTO>.Failure("Vui lòng nhập tên danh mục.");
            }

            if (name.Length > 100)
            {
                return Result<CategoryDTO>.Failure("Tên danh mục không được vượt quá 100 ký tự.");
            }

            var exists = await _categoryRepository.CategoryExistsAsync(0, userId, name, request.Type);
            if (exists)
            {
                return Result<CategoryDTO>.Failure("Danh mục đã tồn tại.");
            }

            var category = new CategoryEntity { Name = name, Type = request.Type, UserId = userId };
            await _categoryRepository.AddAsync(category);
            return Result<CategoryDTO>.Success(MapToDto(category));
        }

        public async Task<Result<CategoryDTO>> UpdateAsync(string userId, UpdateCategoryRequestDTO request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, userId);
            if (category == null)
            {
                return Result<CategoryDTO>.Failure("Không tìm thấy danh mục.");
            }

            var name = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                return Result<CategoryDTO>.Failure("Vui lòng nhập tên danh mục.");
            }

            if (name.Length > 100)
            {
                return Result<CategoryDTO>.Failure("Tên danh mục không được vượt quá 100 ký tự.");
            }

            var exists = await _categoryRepository.CategoryExistsAsync(request.Id, userId, name, request.Type);
            if (exists)
            {
                return Result<CategoryDTO>.Failure("Danh mục đã tồn tại.");
            }

            category.Name = name;
            category.Type = request.Type;

            await _categoryRepository.UpdateAsync(category);
            return Result<CategoryDTO>.Success(MapToDto(category));
        }

        public async Task<Result> DeleteAsync(string userId, int categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId, userId);
            if (category == null)
            {
                return Result.Failure("Không tìm thấy danh mục.");
            }

            var hasRelatedData = await _categoryRepository.HasRelatedDataAsync(categoryId, userId);
            if (hasRelatedData)
            {
                return Result.Failure("Không thể xóa danh mục vì đang có giao dịch hoặc ngân sách liên quan.");
            }

            await _categoryRepository.DeleteAsync(categoryId, userId);
            return Result.Success();
        }

        private static CategoryDTO MapToDto(CategoryEntity category) => new(category.Id, category.Name, category.Type);
    }
}
