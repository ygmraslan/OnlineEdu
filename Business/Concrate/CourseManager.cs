using Business.Abstract;
using DataAccess.Abstract;
using Entity.Entities;

namespace Business.Concrate;

public class CourseManager(ICourseRepository courseRepository) : GenericManager<Course>(courseRepository), ICourseService
{
    private readonly ICourseRepository _courseRepository = courseRepository;

    public List<Course> TGetCoursesWithCategories()
    {
        return _courseRepository.GetCoursesWithCategories();
    }

    public Course? TGetCourseWithCategory(int id)
    {
        return _courseRepository.GetCourseWithCategory(id);
    }
}
