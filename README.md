# RoleBasedWebsite

An ASP.NET Core MVC application with role-based authentication featuring two user types: **Admin** and **User**.

## Features

### Authentication & Authorization
- **Two User Roles**: Admin and User
- **Individual Authentication**: Built-in ASP.NET Core Identity
- **SQL Server Database**: Stores users and roles
- **Role-based Access Control**: Different dashboards for each role

### Admin Features
- Admin Dashboard with full system access
- User Management:
  - View all users
  - Create new users with Admin or User role
  - Delete users
  - Change user roles
- System Settings page

### User Features
- User Dashboard with personalized access
- Profile management
- Activity dashboard

## Technology Stack

- **Framework**: ASP.NET Core 9.0 MVC
- **Database**: SQL Server
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Bootstrap 5, HTML, CSS, JavaScript

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQL Server (Express or LocalDB)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository:**
```bash
git clone https://github.com/kamalsaxena2525/RoleBasedWebsite
cd RoleBasedWebsite
```

2. **Update connection string:**
Edit `appsettings.json` and update the connection string with your SQL Server details:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=RoleBasedWebsite;Trusted_Connection=True;TrustServerCertificate=True"
```

3. **Run the application:**
```bash
dotnet run
```

4. **Open browser:**
Navigate to `http://localhost:5120`

### Default Admin Account
- **Email**: admin@admin.com
- **Password**: Admin@123

## Project Structure

```
RoleBasedWebsite/
├── Controllers/
│   ├── AdminController.cs      # Admin dashboard & user management
│   ├── UserController.cs       # User dashboard
│   └── HomeController.cs      # Home page
├── Views/
│   ├── Admin/                 # Admin views
│   ├── User/                  # User views
│   ├── Home/                  # Home page
│   └── Shared/                # Layouts & partial views
├── Data/
│   └── ApplicationDbContext.cs # Database context
├── Models/                     # View models
└── Program.cs                  # Application configuration
```

## Screenshots

### Home Page
- Welcome page with role information
- Login/Register links for unauthenticated users

### Admin Dashboard
- Full access to system management
- User creation and role management

### User Dashboard
- Personalized user experience
- Profile management

## License

This project is for educational purposes.

## Author

Created with ASP.NET Core MVC