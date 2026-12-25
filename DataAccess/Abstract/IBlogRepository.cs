using Entity.Entities;

namespace DataAccess.Abstract;

public interface IBlogRepository : IRepository<Blog>
{
    List<Blog> GetBlogsWithCategories();
    Blog? GetBlogWithCategory(int id);
}
