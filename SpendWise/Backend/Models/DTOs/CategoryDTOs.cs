using SpendWise.Backend.Models.Entities;

namespace SpendWise.Backend.Models.DTOs
{
    public sealed record CategoryDTO(
        int Id,
        string Name,
        CategoryType Type
    );

    public sealed record CreateCategoryRequestDTO(
        string Name,
        CategoryType Type
    );

    public sealed record UpdateCategoryRequestDTO(
        int Id,
        string Name,
        CategoryType Type
    );
}
