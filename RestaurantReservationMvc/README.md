# Restaurant Reservation MVC

An ASP.NET Core MVC implementation of the restaurant reservation system for the assignment. It uses C#, Razor Views, Entity Framework Core, and PostgreSQL.

## Run the project

1. Ensure PostgreSQL is running and the `restaurant_reservation_system` database exists.
2. Provide `ConnectionStrings__DefaultConnection` through an environment variable or user secret. Never commit database credentials.
3. From this directory, run:

```powershell
dotnet restore
dotnet run
```

For local development, set the connection string as a user secret from this directory:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=restaurant_reservation_system;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
```

4. Open the URL printed by ASP.NET Core.

The application creates the MVC and ASP.NET Core Identity tables on startup and seeds development Admin and Customer accounts. Change the development passwords before deployment.

## Main features

- Home dashboard with project purpose and navigation.
- Reservation list with search and status filtering.
- Create reservation form with required-field, email, phone, range, and length validation.
- Edit reservation form with status management.
- Details page and delete confirmation page.
- PostgreSQL persistence through EF Core and Npgsql.
- User-to-reservation foreign-key relationship.
- Duplicate time-slot capacity validation and meaningful error messages.
- ASP.NET Core Identity registration and login with Admin and Customer roles.
- Admin approval/rejection workflow with table assignment.
- Customer-owned reservation access and CRUD authorization.

## Database design

- `MvcUsers`: customer identity, email, role, and primary key.
- `MvcReservations`: booking details and `UserId` foreign key to `MvcUsers`.
- `AspNetUsers`, `AspNetRoles`, and related tables: authentication and role membership.
- The MVC tables are intentionally separate from the existing Node/Sequelize tables because their column types and naming conventions differ.
- Unique indexes protect user email addresses and reservation reference numbers.

## Assessment mapping

- **MVC structure:** Models, `ReservationsController`, and Razor Views are separated.
- **Database connectivity:** `ApplicationDbContext` uses the PostgreSQL Npgsql provider.
- **CRUD:** Create, list/read, edit/update, details, and delete actions are implemented.
- **Interface:** Shared layout, navigation, responsive Bootstrap tables, and forms.
- **Validation:** DataAnnotations and server-side capacity checks display validation feedback.
- **Testing:** Create or edit a booking, verify it appears in the list, refresh the page, then edit and delete it to demonstrate persistence.
- **Roles:** Customers manage only their own bookings; Admin users approve, reject, and assign tables.

## Development accounts

The startup seed creates these accounts only for local development:

- Admin: `admin@fiacreeats.com` / `Admin@12345`
- Customer: `customer@fiacreeats.com` / `Customer@12345`

Do not use these credentials in production.
