# BlogSpace — C# Blogging Platform

An ASP.NET Core MVC blogging platform with SQL Server, ASP.NET Core Identity, CRUD posts, likes, comments, tags, notifications, search and pagination.

## Requirements

- Windows 10/11 (recommended for the SQL Server setup below)
- .NET 10 SDK
- Visual Studio Code
- C# Dev Kit extension for VS Code
- SQL Server Express / SQL Server Developer, or SQL Server LocalDB
- SQL Server Management Studio (SSMS), optional

The project targets .NET 10 and Entity Framework Core 10. See Microsoft's .NET and EF Core documentation for supported versions.

## 1. Install tools

1. Install the .NET 10 SDK: https://dotnet.microsoft.com/download/dotnet/10.0
2. Install Visual Studio Code: https://code.visualstudio.com/
3. In VS Code, install **C# Dev Kit**.
4. Install SQL Server Express or SQL Server Developer: https://www.microsoft.com/sql-server/sql-server-downloads
5. Optional: install SQL Server Management Studio: https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms

## 2. Configure SQL Server

Open `appsettings.json`. The included connection string expects a local SQL Server instance named `localhost` using Windows authentication:

```json
"DefaultConnection": "Server=localhost;Database=BlogSpaceDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

If your SQL Server instance is named `SQLEXPRESS`, change it to:

```text
Server=localhost\\SQLEXPRESS;Database=BlogSpaceDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

If you use LocalDB on Windows, use:

```text
Server=(localdb)\\MSSQLLocalDB;Database=BlogSpaceDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

Use the server/instance name that is actually installed and running on your computer. Do not publish real production credentials in `appsettings.json`.

## 3. Open the project

1. Extract `BlogSpace.zip`.
2. Open the extracted `BlogSpace` folder in VS Code.
3. Open **Terminal → New Terminal**.
4. Run:

```bash
dotnet --info
dotnet restore
```

## 4. Create the database

Install the EF Core command-line tool once:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

If it is already installed, update it:

```bash
dotnet tool update --global dotnet-ef --version 10.0.0
```

Create the first migration and database:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The migration creates the BlogSpace database and tables for Identity users, posts, comments, likes, tags, post-tag links and notifications.

## 5. Run the website

```bash
dotnet run
```

Open the HTTPS or HTTP URL printed in the terminal, usually:

- `https://localhost:7xxx`
- `http://localhost:5xxx`

Accept the local development HTTPS certificate prompt if one appears. To trust the development certificate on Windows, run:

```bash
dotnet dev-certs https --trust
```

## 6. Test the main features

1. Select **Get started** and register an account.
2. Log in and select **Write a story**.
3. Enter a title, short excerpt, content (at least 30 characters), optional image URL and comma-separated tags.
4. Publish the story.
5. Open the story to like it and add comments.
6. Register a second account in another browser/private window to test notifications when another user likes or comments.
7. Search from the home page and use pagination when there are enough posts.
8. Edit or delete your own posts and delete your own comments (or comments on your own post).

## Folder structure

```text
BlogSpace/
├── Controllers/
│   ├── AccountController.cs
│   ├── HomeController.cs
│   ├── NotificationsController.cs
│   └── PostsController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Comment.cs
│   ├── Notification.cs
│   ├── Post.cs
│   ├── PostLike.cs
│   ├── PostTag.cs
│   └── Tag.cs
├── ViewModels/
│   ├── CommentFormViewModel.cs
│   ├── PagedResult.cs
│   └── PostFormViewModel.cs
├── Views/
│   ├── Account/
│   ├── Home/
│   ├── Notifications/
│   ├── Posts/
│   └── Shared/
├── wwwroot/css/site.css
├── appsettings.json
├── BlogSpace.csproj
└── Program.cs
```

## Important notes

- Passwords are hashed and managed by ASP.NET Core Identity; the application does not store plain-text passwords.
- Forms use anti-forgery validation.
- Post edit/delete actions check ownership.
- Likes have a unique database index per post and user.
- The included notification system creates in-app notifications for post likes and comments. It does not send email or browser push notifications.
- The cover image field accepts an image URL. For a production deployment, validate allowed image hosts and implement controlled image uploads.
- This is a learning-project foundation. Before public deployment, add email confirmation, password reset, rate limiting, moderation/reporting, robust rich-text sanitization, logging, backups, secure secrets management and production hosting configuration.
- If the database already exists with an older schema, create a new development database or use EF migrations carefully rather than deleting data.
