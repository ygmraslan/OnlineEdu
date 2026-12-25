using Entity.Entities;

namespace Business.Abstract;

public interface IBlogService : IGenericService<Blog>
{
    List<Blog> TGetBlogsWithCategories();
    Blog? TGetBlogWithCategory(int id);
}
