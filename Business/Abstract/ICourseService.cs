using Entity.Entities;

namespace Business.Abstract;

public interface ICourseService : IGenericService<Course>
{
    List<Course> TGetCoursesWithCategories();
    Course? TGetCourseWithCategory(int id);
}
