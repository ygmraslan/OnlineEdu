using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.CourseCategoryDtos;
using OnlineEduUI.DTOs.CourseDtos;
using OnlineEduUI.Models;

namespace OnlineEduUI.Controllers;

public class CourseController(IHttpClientFactory clientFactory) : SiteBaseController(clientFactory)
{
    public async Task<IActionResult> Index(int? categoryId)
    {
        var courses = await GetListAsync<ResultCourseDto>("courses/GetShownCourses");

        return View(new CourseListViewModel
        {
            Categories = await GetListAsync<ResultCourseCategoryDto>("coursecatagories/GetShownCategories"),
            Courses = courses.Where(x => categoryId is null || x.CourseCategoryId == categoryId).ToList(),
            SelectedCategoryId = categoryId
        });
    }
}
