using MikePhones.Application.DTOs.Categories;
using MikePhones.Application.Interfaces.Repositories;
using MikePhones.Application.Interfaces.Services;
using MikePhones.Application.Utilities;
using MikePhones.Domain.Entities;

namespace MikePhones.Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(Map).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        return category is null ? null : Map(category);
    }

    public async Task<CategoryDto> CreateAsync(UpsertCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Slug = SlugGenerator.Generate(request.Name),
            IsActive = request.IsActive
        };

        await categoryRepository.AddAsync(category, cancellationToken);
        return Map(category);
    }

    public async Task<bool> UpdateAsync(int id, UpsertCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return false;
        }

        category.Name = request.Name.Trim();
        category.Description = request.Description.Trim();
        category.Slug = SlugGenerator.Generate(request.Name);
        category.IsActive = request.IsActive;
        category.UpdatedAtUtc = DateTime.UtcNow;

        await categoryRepository.UpdateAsync(category, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return false;
        }

        await categoryRepository.DeleteAsync(category, cancellationToken);
        return true;
    }

    private static CategoryDto Map(Category category) =>
        new()
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            IsActive = category.IsActive
        };
}
