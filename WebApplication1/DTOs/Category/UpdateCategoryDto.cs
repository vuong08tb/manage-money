namespace WebApplication1.DTOs.Category
{
    public class UpdateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Expense";
        public string? Description { get; set; } 
    }
}
