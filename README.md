# Fiacre Eats Restaurant Reservation System

A database-backed restaurant reservation system built with ASP.NET Core MVC, Razor Views, Entity Framework Core, and PostgreSQL.

## Project features

- Fiacre Eats home dashboard and shared responsive navigation.
- Customer registration, login, logout, and role-based authorization.
- Reservation create, list, search, filter, details, edit, and delete operations.
- PostgreSQL persistence through Entity Framework Core and Npgsql.
- Admin dashboard with reservation counts, approval, rejection, and table assignment.
- Validation for required fields, email, phone, guest limits, dates, times, and booking capacity.
- Color-coded reservation statuses and success/error feedback.
- Local hero image, branded error page, privacy information, and light/dark theme support.
- Automated tests for validation, admin workflow, and customer authorization.

## Technology stack

- .NET 10 and ASP.NET Core MVC
- C# and Razor Views
- Entity Framework Core
- Npgsql PostgreSQL provider
- ASP.NET Core Identity
- Bootstrap and custom CSS
- xUnit automated tests

## Requirements

Install the following before running the application:

- Visual Studio with ASP.NET Core/.NET 10 support, or the .NET 10 SDK.
- PostgreSQL running on `localhost:5432`.
- A PostgreSQL database named `restaurant_reservation_system`.

Create the database in pgAdmin or with PostgreSQL SQL:

```sql
CREATE DATABASE restaurant_reservation_system;
```

## Secure database configuration

The tracked `RestaurantReservationMvc/appsettings.json` intentionally contains no database password. Configure the local connection string with ASP.NET Core user secrets from the repository root:

```powershell
cd RestaurantReservationMvc
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=restaurant_reservation_system;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
```

Do not commit passwords or other credentials to source control.

## Run the application

From the repository root:

```powershell
dotnet restore
dotnet run --project "RestaurantReservationMvc\RestaurantReservationMvc.csproj"
```

Open the URL shown in the terminal, normally:

- http://localhost:5071
- https://localhost:7164

Keep the terminal running while using the application. On startup, the application creates the required Identity and MVC tables if needed and seeds development roles, accounts, and a sample reservation.

## Development accounts

- Admin: `admin@fiacreeats.com` / `Admin@12345`
- Customer: `customer@fiacreeats.com` / `Customer@12345`

Change these development credentials before any deployment.

## Run tests

Run the automated reservation and authorization tests from the repository root:

```powershell
dotnet test "RestaurantReservationMvc.Tests\RestaurantReservationMvc.Tests.csproj"
```

The tests cover invalid reservation input, administrator approval, administrator rejection, and preventing a customer from viewing another customer's reservation.

## Project structure

```text
Restaurant_reservation_system-master/
├── RestaurantReservationMvc/
│   ├── Controllers/       MVC request and CRUD actions
│   ├── Data/              EF Core context and database seeding
│   ├── Models/             Database entities and form models
│   ├── Views/              Razor pages and shared layout
│   ├── wwwroot/            CSS, JavaScript, libraries, and local images
│   ├── Program.cs          Service registration and application pipeline
│   └── README.md           Detailed MVC project notes
├── RestaurantReservationMvc.Tests/
│   └── ReservationWorkflowTests.cs
├── PROJECT_REPORT.md       Submission report
└── README.md               This project guide
```

## Database and security notes

The application creates tables at startup for local coursework demonstration. The main database tables are `MvcUsers` and `MvcReservations`; ASP.NET Core Identity tables support authentication and roles. Reservation records use a foreign key to the application user and unique indexes protect email addresses and reservation references.

For production, use migrations or a controlled deployment script instead of startup schema creation, replace the development credentials, upgrade dependencies when compatible security updates are available, and use managed secret storage.

## Submission documentation

See [PROJECT_REPORT.md](PROJECT_REPORT.md) for the project problem statement, objectives, database design, MVC structure, CRUD implementation, validation, authorization, testing, and demonstration procedure.