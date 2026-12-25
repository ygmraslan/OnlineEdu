using Entity.Entities;

namespace DataAccess.Abstract;

public interface ICourseRepository : IRepository<Course>
{
    List<Course> GetCoursesWithCategories();
    Course? GetCourseWithCategory(int id);
}
