using DataAccess.Context;
using Entity.Entities;

namespace DataAccess.SeedData;

/// <summary>Sample content for local development. Tables that already have rows are left alone.</summary>
public static class SampleData
{
    public static void Seed(OnlineEduContext context)
    {
        if (!context.Banners.Any())
        {
            context.Banners.AddRange(
                new Banner { Tittle = "Learn new skills at your own pace", ImageUrl = "/images/banner-1.svg" },
                new Banner { Tittle = "Courses for every level", ImageUrl = "/images/banner-2.svg" });
        }

        if (!context.Abouts.Any())
        {
            context.Abouts.Add(new About
            {
                Description = "OnlineEdu brings practical courses together in one place. Pick a topic, follow the lessons and build something of your own along the way.",
                ImageUrl1 = "/images/about-1.svg",
                ImageUrl2 = "/images/about-2.svg",
                Item1 = "Project based lessons",
                Item2 = "Learn at your own pace",
                Item3 = "Beginner friendly",
                Item4 = "Access from any device"
            });
        }

        if (!context.CourseCategories.Any())
        {
            context.CourseCategories.AddRange(
                new CourseCategory
                {
                    Name = "Web Development", Icon = "mdi mdi-web", IsShown = true,
                    Description = "Build modern sites and APIs.",
                    Courses =
                    [
                        new Course { Name = "ASP.NET Core from Scratch", ImageUrl = "/images/course-1.svg", Price = 499.90m, IsShown = true },
                        new Course { Name = "React Fundamentals", ImageUrl = "/images/course-2.svg", Price = 399.90m, IsShown = true }
                    ]
                },
                new CourseCategory
                {
                    Name = "Data", Icon = "mdi mdi-database", IsShown = true,
                    Description = "Query, model and understand data.",
                    Courses =
                    [
                        new Course { Name = "SQL Server Basics", ImageUrl = "/images/course-3.svg", Price = 299.90m, IsShown = true },
                        new Course { Name = "Python for Data Analysis", ImageUrl = "/images/course-4.svg", Price = 449.90m, IsShown = true }
                    ]
                },
                new CourseCategory
                {
                    Name = "Design", Icon = "mdi mdi-palette", IsShown = true,
                    Description = "Design clear, usable interfaces.",
                    Courses =
                    [
                        new Course { Name = "UI Design Principles", ImageUrl = "/images/course-5.svg", Price = 349.90m, IsShown = true },
                        new Course { Name = "Design Systems (draft)", ImageUrl = "/images/course-6.svg", Price = 379.90m, IsShown = false }
                    ]
                });
        }

        if (!context.BlogCategories.Any())
        {
            context.BlogCategories.AddRange(
                new BlogCategory
                {
                    Name = "Software",
                    Blogs =
                    [
                        new Blog
                        {
                            Title = "How to start learning web development", ImageUrl = "/images/blog-1.svg", BlogDate = new DateTime(2025, 6, 2),
                            Content = "Start small. Build one page with HTML and CSS, then make it interactive.\n\nOnce that feels comfortable, add a backend and store your data in a database. Finishing small projects teaches more than collecting tutorials."
                        },
                        new Blog
                        {
                            Title = "What is a layered architecture?", ImageUrl = "/images/blog-2.svg", BlogDate = new DateTime(2025, 6, 14),
                            Content = "A layered application separates its responsibilities: entities, data access, business rules and presentation.\n\nEach layer only talks to the one below it, which keeps changes in one place."
                        }
                    ]
                },
                new BlogCategory
                {
                    Name = "Study Tips",
                    Blogs =
                    [
                        new Blog
                        {
                            Title = "Building a study habit that lasts", ImageUrl = "/images/blog-3.svg", BlogDate = new DateTime(2025, 6, 20),
                            Content = "Short, regular sessions work better than one long weekend.\n\nPick a fixed time, write down what you will finish, and stop while you still want to continue."
                        }
                    ]
                });
        }

        if (!context.Contacts.Any())
        {
            context.Contacts.Add(new Contact
            {
                Address = "123 Sample Street, Istanbul",
                Phone = "+90 000 000 00 00",
                Email = "hello@example.com",
                MapUrl = "https://www.openstreetmap.org/export/embed.html?bbox=28.95%2C41.00%2C29.05%2C41.06"
            });
        }

        if (!context.SocialMedias.Any())
        {
            context.SocialMedias.AddRange(
                new SocialMedia { Tittle = "LinkedIn", Icon = "mdi mdi-linkedin", Url = "https://www.linkedin.com" },
                new SocialMedia { Tittle = "YouTube", Icon = "mdi mdi-youtube-play", Url = "https://www.youtube.com" });
        }

        if (!context.Testimonials.Any())
        {
            context.Testimonials.AddRange(
                new Testimonial { Name = "Sample Student 1", Tittle = "Web Development", ImageUrl = "/images/avatar-1.svg", Star = 5, Comment = "Sample comment: the lessons were clear and easy to follow." },
                new Testimonial { Name = "Sample Student 2", Tittle = "Data", ImageUrl = "/images/avatar-2.svg", Star = 4, Comment = "Sample comment: I liked practising with real queries." },
                new Testimonial { Name = "Sample Student 3", Tittle = "Design", ImageUrl = "/images/avatar-3.svg", Star = 5, Comment = "Sample comment: short lessons that fit into my day." });
        }

        context.SaveChanges();
    }
}
