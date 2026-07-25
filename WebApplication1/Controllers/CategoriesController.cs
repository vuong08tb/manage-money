using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Category;
using WebApplication1.Models;
using WebApplication1.Repository;

namespace WebApplication1.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepo;
        public CategoriesController(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        // api/categories
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return Ok(categories);
        }
        // api/categories/1
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        // post api/categories
        [HttpPost]
        public async Task<ActionResult> Create(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Type = dto.Type,
                Description = dto.Description
            };
            await _categoryRepo.CreateAsync(category);
            return CreatedAtAction(nameof(GetById), new { id = category.Id },category);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>Update( int id,[FromBody]UpdateCategoryDto dto)
        {
            var category = await _categoryRepo.UpdateAsync(id,dto);
            if (category == null)
            {
                return NotFound(
                    "Category not found");
            }

            return NoContent();
        }
        // DELETE: api/categories/1
        [HttpDelete("{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            var category =
                await _categoryRepo
                .DeleteAsync(id);

            if (category == null)
            {
                return NotFound(
                    "Category not found");
            }

            return NoContent();
        }



    }
}
