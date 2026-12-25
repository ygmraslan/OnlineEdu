using DataAccess.Abstract;
using DataAccess.Context;
using Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class CourseRepository(OnlineEduContext context) : GenericRepository<Course>(context), ICourseRepository
{
    public List<Course> GetCoursesWithCategories()
    {
        return Table.AsNoTracking().Include(x => x.CourseCategory).OrderBy(x => x.Name).ToList();
    }

    public Course? GetCourseWithCategory(int id)
    {
        return Table.AsNoTracking().Include(x => x.CourseCategory).FirstOrDefault(x => x.CourseId == id);
    }
}
