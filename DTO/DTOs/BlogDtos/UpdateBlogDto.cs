using System.ComponentModel.DataAnnotations;
using DTO.DTOs.BlogCategoryDtos;

namespace DTO.DTOs.BlogDtos;

public class UpdateBlogDto
{
    public int BlogId { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string ImageUrl { get; set; }
    public DateTime BlogDate { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int BlogCategoryId { get; set; }
}