using WebApplication1.DTOs.Category;
using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category category);
        Task<Category?> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto);
        Task<Category?> DeleteAsync(int id);
    }
}
