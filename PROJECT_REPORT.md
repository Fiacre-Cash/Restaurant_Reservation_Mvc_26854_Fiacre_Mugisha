# Fiacre Eats Restaurant Reservation System

## Project Report

**Project type:** ASP.NET Core MVC web application  
**Database:** PostgreSQL  
**ORM/provider:** Entity Framework Core with Npgsql  
**Brand:** Fiacre Eats

---

## 1. Introduction

### 1.1 Problem statement

Restaurants need a reliable way to record table reservations, manage customer information, and control booking availability. A paper-based or informal process can lead to incomplete information, duplicate time slots, lost bookings, and poor communication between customers and restaurant staff.

The Fiacre Eats Restaurant Reservation System provides a database-backed web application for creating and managing restaurant reservations. Customers can register, sign in, create bookings, review their reservations, edit booking details, and delete bookings. Authorized administrators can review all bookings, approve or reject reservations, and assign table numbers.

### 1.2 Project objectives

The main objectives are to:

- Build a working ASP.NET Core MVC application with a clear Models, Views, and Controllers structure.
- Connect the application to a PostgreSQL database.
- Design database entities with primary keys, validation rules, unique values, and relationships.
- Implement complete reservation CRUD functionality.
- Provide clear navigation and a consistent user interface using a shared Razor layout.
- Validate user input and prevent invalid or unavailable reservations.
- Protect customer data using authentication and authorization.
- Seed sample users and reservation data for demonstration and testing.
- Verify the application with automated tests and manual CRUD testing.

### 1.3 Intended users

The system has two main user roles:

- **Customers:** register, sign in, and manage their own reservations.
- **Administrators:** review all reservations, approve or reject bookings, and assign tables.

---

## 2. Database design

### 2.1 Database technology

The application uses PostgreSQL. Entity Framework Core provides database access and Npgsql is the PostgreSQL provider. The database name used by the application is `restaurant_reservation_system`.

The database must be created in PostgreSQL before the application starts. On startup, the application creates the required tables if they do not already exist and inserts development sample records.

### 2.2 Main entities

The application uses two application-level entities:

#### MvcUsers

| Field | Type | Constraints and purpose |
|---|---|---|
| Id | integer | Primary key, identity-generated |
| Name | varchar(100) | Required customer or administrator name |
| Email | varchar(150) | Required and unique |
| Role | varchar(20) | Stores Customer or Admin |
| IdentityUserId | varchar(450) | Links the application user to ASP.NET Core Identity |

#### MvcReservations

| Field | Type | Constraints and purpose |
|---|---|---|
| Id | integer | Primary key, identity-generated |
| RefNumber | varchar(20) | Required and unique booking reference |
| FullName | varchar(100) | Required guest name |
| Email | varchar(150) | Required email address |
| Phone | varchar(30) | Required contact number |
| Date | timestamp | Required reservation date |
| Time | time | Required reservation time |
| Guests | integer | Valid range of 1–20 guests |
| TableNumber | integer | Valid range of 1–50 tables |
| Seating | varchar(20) | Any, Indoor, Outdoor, or Window |
| Occasion | varchar(50) | Optional occasion description |
| SpecialRequests | varchar(500) | Optional guest requests |
| Status | varchar(20) | Pending, Approved, Rejected, or Cancelled |
| UserId | integer | Foreign key to MvcUsers |

The `UserId` foreign key creates a one-to-many relationship: one user can have many reservations, while each reservation belongs to one user. The relationship uses restricted deletion so that a user cannot be deleted while related reservations still exist. Unique indexes protect email addresses and reservation reference numbers.

ASP.NET Core Identity tables are also created for login credentials, roles, claims, and authentication data. These tables are connected to the application user record through `IdentityUserId`.

### 2.3 Sample records

The startup seeder creates development accounts and sample data:

- Administrator: `admin@fiacreeats.com`
- Customer: `customer@fiacreeats.com`
- Sample reservation: reference `FE-DEMO01`

The development credentials are for local demonstration only and must not be used in a production deployment.

---

## 3. Application structure

The project is an ASP.NET Core Web App using the Model-View-Controller pattern.

### Models

The model layer contains:

- `Reservation` for booking data and validation rules.
- `User` for application customer and administrator data.
- `LoginViewModel` and `RegisterViewModel` for account forms.
- `ErrorViewModel` for error-page request references.

Data annotations such as `Required`, `EmailAddress`, `Phone`, `Range`, and `StringLength` provide server-side and client-side validation.

### Views

Razor views provide the user interface. The shared `_Layout.cshtml` supplies consistent branding, navigation, sign-in/sign-out controls, theme switching, and footer content. Reservation views include:

- `Index` for listing, searching, and filtering reservations.
- `Create` for entering a new reservation.
- `Edit` for changing reservation information.
- `Details` for viewing a complete booking.
- `Delete` for confirmation before removal.

Additional views provide the home dashboard, privacy information, account registration and login, administrator dashboard, and branded error handling.

### Controllers

- `HomeController` serves the dashboard, privacy page, and error page.
- `AccountController` handles registration, login, and logout.
- `ReservationsController` handles reservation CRUD operations, access control, capacity validation, and date/time validation.
- `AdminController` handles administrator review, approval, rejection, and table assignment.

### Configuration

The application registers the PostgreSQL Entity Framework Core context and ASP.NET Core Identity services in `Program.cs`. Database credentials are stored in ASP.NET Core user secrets rather than tracked in `appsettings.json`.

---

## 4. Application features

### 4.1 Home dashboard and navigation

The home page introduces Fiacre Eats and provides clear calls to action for making or viewing reservations. The shared navigation allows users to access the home page, their reservations, the administrator dashboard when authorized, authentication pages, and the theme switcher.

### 4.2 Create reservation

Authenticated customers can submit a reservation containing:

- Guest name and contact details.
- Date and time.
- Number of guests.
- Table preference or requested table number.
- Seating preference.
- Occasion and special requests.

A unique reservation reference is generated when the record is saved. New reservations receive the `Pending` status.

### 4.3 List and read reservations

The reservation list displays the reference, guest, date, time, number of guests, table information, and status in a readable table. Users can search by guest or email and filter by Pending, Approved, Rejected, or Cancelled status. Customers only see their own reservations, while administrators can view all reservations.

The details page provides a complete read-only summary of the booking and displays the assigned table only after approval.

### 4.4 Edit reservation

Customers can edit their own guest and booking information. Administrators can additionally update the status and table number. Changes are validated before being saved and a success message confirms the update.

### 4.5 Delete reservation

The delete page shows the reservation reference and guest name before deletion. The user must confirm the operation using the delete button. After deletion, the system redirects to the reservation list and displays a success message.

### 4.6 Administrator workflow

The administrator dashboard displays summary counts for total, pending, approved, rejected, and cancelled reservations. Pending reservations can be approved with a table number or rejected. The status badge and confirmation message communicate the result clearly.

---

## 5. Validation, error handling, and security

The application validates input at multiple levels:

- Required fields prevent incomplete submissions.
- Email and phone validation check contact information.
- Guest and table ranges prevent invalid numbers.
- String length restrictions protect database fields.
- Passwords require at least eight characters and a special character.
- Past reservation dates are rejected.
- Same-day times that have already passed are rejected.
- Capacity validation prevents more than five bookings for the same date and time.
- Unique reference numbers and email indexes prevent duplicates.

Authentication is implemented with ASP.NET Core Identity. The `[Authorize]` attribute protects reservation pages, and the administrator dashboard requires the Admin role. Customers cannot view, edit, or delete another customer’s reservation. All state-changing POST actions use antiforgery validation.

The application includes a branded error page for unexpected errors. In production, detailed exception information is not shown to users. Database credentials are kept in local user secrets and are not committed to source control.

---

## 6. Testing and verification

### 6.1 Automated tests

The `RestaurantReservationMvc.Tests` project contains four automated tests:

1. Invalid guest counts fail model validation.
2. Administrator approval changes the status to Approved and assigns the selected table.
3. Administrator rejection changes the status to Rejected.
4. A customer attempting to view another customer’s reservation receives a forbidden result.

All four tests pass successfully.

### 6.2 Manual demonstration procedure

The application can be demonstrated as follows:

1. Start PostgreSQL and create the `restaurant_reservation_system` database.
2. Configure the local connection string using ASP.NET Core user secrets.
3. Run the MVC project and open `http://localhost:5071`.
4. Sign in as the sample customer.
5. Create a reservation and verify that it appears in the reservation list.
6. Refresh the browser and verify that the record persists in PostgreSQL.
7. Edit the reservation and verify the success message and changed values.
8. View the details page.
9. Delete the reservation and confirm that it is removed.
10. Sign in as the administrator.
11. Approve a pending reservation with a table number, then verify the Approved status.
12. Reject another pending reservation and verify the Rejected status.
13. Try invalid dates, invalid guest counts, and unavailable time slots to demonstrate validation.

### 6.3 Build verification

The production project builds successfully. The automated test project builds and reports four passing tests. NuGet audit warnings remain for packages that require a coordinated major-runtime upgrade; the application currently targets .NET 10 and no compatible safe patch was available during validation.

---

## 7. Conclusion

Fiacre Eats meets the core requirements for a database-backed ASP.NET Core MVC restaurant reservation system. It provides a clear MVC structure, PostgreSQL persistence, related database entities, complete reservation CRUD, role-based access, validation, feedback messages, sample records, and automated verification.

The system is suitable for a classroom demonstration and submission. Before production use, the development credentials should be changed, dependency advisories should be addressed through a planned framework upgrade, and a production database migration strategy should replace startup schema creation.
