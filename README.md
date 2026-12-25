# OnlineEdu

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![EF Core 8](https://img.shields.io/badge/EF_Core-8.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

An online education platform with a public website, an admin panel and a REST API, built on an N-tier architecture.

![Home page](docs/images/home.png)

## Features

**Website**
- Home page with banners, course categories, courses, testimonials and recent blog posts
- Course list with category filter
- Blog list and detail pages
- Contact form and newsletter subscription

**Admin panel**
- Sign-in with hashed passwords and a limit on failed attempts
- Dashboard with content totals
- Content management for courses, blog posts, categories, banners, about, contact, social media, testimonials and subscribers
- Inbox for messages sent through the contact form

**API**
- Token authentication; every endpoint is closed unless it serves the public website
- CRUD endpoints for every module, documented with Swagger
- Input validation and meaningful status codes (`400`, `401`, `404`, `409`, `429`)

## Screenshots

| Courses | Admin sign-in |
|---|---|
| ![Course list](docs/images/courses.png) | ![Admin sign-in](docs/images/admin-login.png) |

| Dashboard | Course management |
|---|---|
| ![Admin dashboard](docs/images/admin-dashboard.png) | ![Course management](docs/images/admin-courses.png) |

## Architecture

The website never touches the database. It calls the API over HTTP, and the API works through the service and repository layers.

```mermaid
flowchart LR
    UI[OnlineEduUI] -->|HTTP| API[OnlineEduApi]
    API --> B[Business]
    B --> D[DataAccess]
    D --> DB[(SQL Server)]
```

| Project | Responsibility |
|---|---|
| `Entity` | Domain entities |
| `DataAccess` | EF Core context, migrations, repositories and sample data |
| `Business` | Service layer |
| `DTO` | Request and response models of the API |
| `OnlineEduApi` | REST API |
| `OnlineEduUI` | MVC website and admin panel |

## Getting started

### Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB, or any SQL Server instance

### Run the project

```bash
git clone https://github.com/ygmraslan/OnlineEdu.git
cd OnlineEdu
dotnet dev-certs https --trust
```

Choose the first admin account. It is stored on your machine only, and the password needs at least 10 characters:

```bash
dotnet user-secrets set "AdminAccount:Email" "<your e-mail>" --project OnlineEduApi
dotnet user-secrets set "AdminAccount:Password" "<your password>" --project OnlineEduApi
```

Start the API and the website in two separate terminals:

```bash
dotnet run --project OnlineEduApi --launch-profile https
```

```bash
dotnet run --project OnlineEduUI --launch-profile https
```

On first start in Development, the API creates the database, the admin account and sample content.

Once both are running, open these addresses on your own machine:

| | Address |
|---|---|
| Website | `https://localhost:7131` |
| Admin panel | `https://localhost:7131/Admin` |
| Swagger | `https://localhost:7061/swagger` |

### Use a different SQL Server

Keep your connection string out of the repository with user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project OnlineEduApi
```
