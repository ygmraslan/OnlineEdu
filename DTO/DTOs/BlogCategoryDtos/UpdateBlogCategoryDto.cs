using DTO.DTOs.BlogDtos;

namespace DTO.DTOs.BlogCategoryDtos;

public class UpdateBlogCategoryDto
{
    public int BlogCategoryId { get; set; }
    public string Name { get; set; }
}