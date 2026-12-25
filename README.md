# OnlineEdu

Online education platform with a public site, an admin panel and a REST API.
Built with ASP.NET Core 8, Entity Framework Core and SQL Server.

## Features

**Public site**
- Home page with banners, categories, courses, testimonials and the latest posts
- Course list with a category filter
- Blog list and detail pages
- Contact form and newsletter subscription

**Admin panel** (`/Admin`)
- Dashboard with totals
- Create, update and delete screens for courses, blog posts, categories, banners,
  about, contact, social media, testimonials and subscribers
- Message inbox

> The admin panel and the API have no sign-in yet. Do not publish the project as it is.

## Structure

| Project | Role |
|---|---|
| `Entity` | Entities |
| `DataAccess` | EF Core context, migrations, repositories, sample data |
| `Business` | Services |
| `DTO` | Data transfer objects of the API |
| `OnlineEduApi` | REST API with Swagger |
| `OnlineEduUI` | MVC site and admin panel, talks to the API over HTTP |

## Getting started

Requires the .NET 8 SDK and SQL Server LocalDB (or any SQL Server).

```bash
dotnet dev-certs https --trust
dotnet run --project OnlineEduApi --launch-profile https
dotnet run --project OnlineEduUI --launch-profile https
```

- Site: https://localhost:7131
- Admin: https://localhost:7131/Admin
- Swagger: https://localhost:7061/swagger

In Development the API creates the database and adds sample content on first start.

To use another SQL Server, keep the connection string out of the repository:

```bash
dotnet user-secrets init --project OnlineEduApi
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project OnlineEduApi
```
