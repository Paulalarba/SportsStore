# SportsStore

SportsStore is an ASP.NET Core MVC sample application for a simple online retail store. It demonstrates product browsing, shopping cart management, checkout flow, database-backed persistence with Entity Framework Core, and server-side session state.

## Features

- Product catalog browsing by category
- Product detail pages
- Shopping cart stored in server session
- Checkout workflow with order creation
- Database seeding for initial sample data
- Uses ASP.NET Core MVC with views, controllers, and view components
- Uses Entity Framework Core with SQL Server (LocalDB)

## Tech Stack

- ASP.NET Core 10
- ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server / LocalDB
- Razor views
- Server-side session state
- C#
- HTML, CSS, JavaScript

## Project structure

- `Controllers/`
  - `HomeController.cs` - homepage and product listing
  - `ProductController.cs` - product details and category filtering
  - `CartController.cs` - cart actions and cart UI
  - `CheckoutController.cs` - checkout and order completion

- `Models/`
  - `Data/ApplicationDbContext.cs` - EF Core DB context
  - `Data/DbInitializer.cs` - data seeding logic
  - `Entities/` - entity classes: `Product`, `Category`, `CartItem`, `Order`, `OrderLine`
  - `ViewModels/` - view model classes used by pages and components
  - `ViewComponents/` - reusable UI pieces for category list and cart summary

- `Services/`
  - `ICartService.cs` - cart service contract
  - `CartService.cs` - cart manipulation using session state

- `Views/` - Razor views for layout, home, product, cart, checkout, and shared components
- `wwwroot/` - static assets including CSS, JS, product images, and libraries

## Requirements

- .NET 10 SDK
- SQL Server LocalDB or a compatible SQL Server instance

## Configuration

The application uses the connection string defined in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AthleticaStore;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

If you want to use a different database server, update this value in `appsettings.json` or `appsettings.Development.json`.

## Running the app

1. Open the project folder in Visual Studio or VS Code.
2. Restore dependencies (this is usually automatic):
   ```bash
   dotnet restore
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open the URL shown in the console, usually `https://localhost:5001` or `http://localhost:5000`.

## Database initialization

On startup, the app ensures the database exists and seeds initial data using `DbInitializer.Initialize(...)`.

If you need to recreate the database manually, you can delete the existing LocalDB database and restart the app.

## Development notes

- Sessions are enabled in `Program.cs` and required for the cart experience.
- The cart service is registered as a scoped service and relies on `IHttpContextAccessor`.
- The default route is configured as `{controller=Home}/{action=Index}/{id?}`.

## Useful commands

- Restore packages:
  ```bash
  dotnet restore
  ```
- Build the project:
  ```bash
  dotnet build
  ```
- Run the project:
  ```bash
  dotnet run
  ```

## Troubleshooting

- If EF Core cannot connect, verify `DefaultConnection` and that LocalDB is installed and accessible.
- If views do not render, ensure the app is running with the correct launch profile and `dotnet run` uses the project directory.

## License

This sample project is provided as-is for learning and demonstration purposes.
