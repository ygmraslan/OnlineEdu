using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OnlineEduUI.DTOs.AboutDtos;
using OnlineEduUI.DTOs.BannerDtos;
using OnlineEduUI.DTOs.BlogDtos;
using OnlineEduUI.DTOs.CourseCategoryDtos;
using OnlineEduUI.DTOs.CourseDtos;
using OnlineEduUI.DTOs.TestimonialDtos;
using OnlineEduUI.Models;

namespace OnlineEduUI.Controllers;

public class HomeController(IHttpClientFactory clientFactory) : SiteBaseController(clientFactory)
{
    public async Task<IActionResult> Index()
    {
        var banners = GetListAsync<ResultBannerDto>("banners");
        var abouts = GetListAsync<ResultAboutDto>("abouts");
        var categories = GetListAsync<ResultCourseCategoryDto>("coursecatagories/GetShownCategories");
        var courses = GetListAsync<ResultCourseDto>("courses/GetShownCourses");
        var testimonials = GetListAsync<ResultTestimonialDto>("testimonials");
        var blogs = GetListAsync<ResultBlogDto>("blogs");
        await Task.WhenAll(banners, abouts, categories, courses, testimonials, blogs);

        return View(new HomeViewModel
        {
            Banners = await banners,
            About = (await abouts).FirstOrDefault(),
            Categories = await categories,
            Courses = (await courses).Take(6).ToList(),
            Testimonials = await testimonials,
            Blogs = (await blogs).Take(3).ToList()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
