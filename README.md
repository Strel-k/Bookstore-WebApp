# BookStore Application

A fully functional ASP.NET Core bookstore with CRUD operations and role-based authentication.

## Features

### Authentication & Authorization
- User registration and login
- Role-based access control with 3 roles:
  - **Admin**: Full access to all features
  - **Manager**: Can create, edit, and delete books
  - **Customer**: Can view books only (default role for new registrations)

### Book Management (CRUD)
- **Create**: Add new books (Admin/Manager only)
- **Read**: View all books and book details (All users)
- **Update**: Edit book information (Admin/Manager only)
- **Delete**: Remove books (Admin/Manager only)

### Book Properties
- Title
- Author
- ISBN
- Price
- Stock quantity

## Default Admin Account
- Email: admin@bookstore.com
- Password: admin123

## How to Run
1. Ensure SQL Server is running
2. Update connection string in appsettings.json if needed
3. Run: `dotnet run`
4. Navigate to: https://localhost:5001 or http://localhost:5000

## Database
The application uses Entity Framework Core with SQL Server. Migrations are automatically applied on startup.

## Pages
- `/` - Home page
- `/Books` - List all books
- `/Books/Create` - Add new book (Admin/Manager)
- `/Books/Edit/{id}` - Edit book (Admin/Manager)
- `/Books/Delete/{id}` - Delete book (Admin/Manager)
- `/Books/Details/{id}` - View book details
- `/Account/Login` - User login
- `/Account/Register` - User registration
- `/Account/Logout` - User logout

## Technologies
- ASP.NET Core 10.0
- Entity Framework Core 10.0
- ASP.NET Core Identity
- SQL Server
- Razor Pages
- Bootstrap 5
