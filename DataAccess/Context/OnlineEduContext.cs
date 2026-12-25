using Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context;


public class OnlineEduContext: DbContext
{
    public OnlineEduContext(DbContextOptions options) : base(options)
    {
        
    }
    
    public DbSet<AdminUser> AdminUsers { get; set; }
    public DbSet<About>Abouts { get; set; }
    public DbSet<Banner> Banners { get; set; }
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<BlogCategory> BlogCategories { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseCategory> CourseCategories { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<SocialMedia> SocialMedias { get; set; }
    public DbSet<Subscriber> Subscribers { get; set; }
    public DbSet<Testimonial>Testimonials { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminUser>().Property(x => x.Email).HasMaxLength(256);
        modelBuilder.Entity<AdminUser>().HasIndex(x => x.Email).IsUnique();

        // 'Course' entity'sindeki 'Price' özelliğine hassasiyet ekliyoruz
        modelBuilder.Entity<Course>()
            .Property(c => c.Price)
            .HasColumnType("decimal(18,2)"); // Decimal tipinde, 18 toplam basamak, 2 ondalıklı basamak
    }
}