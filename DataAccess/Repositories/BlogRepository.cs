using DataAccess.Abstract;
using DataAccess.Context;
using Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class BlogRepository(OnlineEduContext context) : GenericRepository<Blog>(context), IBlogRepository
{
    public List<Blog> GetBlogsWithCategories()
    {
        return Table.AsNoTracking().Include(x => x.BlogCategory).OrderByDescending(x => x.BlogDate).ToList();
    }

    public Blog? GetBlogWithCategory(int id)
    {
        return Table.AsNoTracking().Include(x => x.BlogCategory).FirstOrDefault(x => x.BlogId == id);
    }
}
