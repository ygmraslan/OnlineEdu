using Business.Abstract;
using DataAccess.Abstract;
using Entity.Entities;

namespace Business.Concrate;

public class BlogManager(IBlogRepository blogRepository) : GenericManager<Blog>(blogRepository), IBlogService
{
    private readonly IBlogRepository _blogRepository = blogRepository;

    public List<Blog> TGetBlogsWithCategories()
    {
        return _blogRepository.GetBlogsWithCategories();
    }

    public Blog? TGetBlogWithCategory(int id)
    {
        return _blogRepository.GetBlogWithCategory(id);
    }
}
