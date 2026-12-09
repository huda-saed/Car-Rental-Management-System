# Car Rental Management System (Group 2)

C# Windows Forms (.NET 8) + SQL Server (LocalDB / Express). Design: same style as the Login + Dashboard of Car1.

## How to run
1. Open `CarRentalManagementSystem.csproj` in Visual Studio 2022 (workload ".NET desktop development").
2. Press **F5**. On the first start the program creates the database `CarRentalMgmtDB` and the sample data
   from `Database\CarRentalDB.sql` (you can also run this script yourself in SSMS = the "SQL script" deliverable).
3. If your SQL Server is not LocalDB, change the server name in `DatabaseHelper.cs` (`BuildConnectionString`).

## Logins (passwords are stored as PBKDF2 hashes)
| Username | Password | Role |
|---|---|---|
| Group4 | 6849 | Administrator (everything) |
| agent | Agent@123 | Booking Agent (customers, bookings, rentals, returns, reports; cars read-only) |
| accountant | Account@123 | Accountant (payments, maintenance, insurance, reports) |

## Requirements checklist
- 13 related tables with PK/FK/CHECK/UNIQUE: see `Docs\ERD.png`
- Secure login, 3 roles, lock-out after 5 wrong passwords
- CRUD + search + validation on cars, customers, bookings, maintenance, insurance, users; rentals, returns, payments follow business rules
- OOP: `AppUser` -> 3 role classes, `Person` -> `Customer`, `ModuleForm` -> 9 screens (each has its own .Designer.cs), `BaseRepository` -> 14 repositories, services = business logic
- Data-access layer (`Data\`) - no SQL inside form buttons
- Reports (DataGridView + Print Preview + Print + CSV): available cars, active rentals, revenue per car, overdue returns,
  customer history (+ bonus: monthly revenue, reminders). Printable documents: rental contract, final invoice, payment receipt
- Diagrams: `Docs\ERD.png`, `Docs\UseCase.png`, `Docs\ClassDiagram.png`

## Bonus features
Reminders bell (insurance, maintenance, overdue cars, licence expiry), transactions (issue/return all-or-nothing),
blacklist enforcement, availability check, late/fuel/damage charges, deposit applied/refund, audit log, database backup,
settings table (late-fee multiplier...), account lock-out, CSV export, revenue chart.

## Group work division (6 members)
1 Login/Users/Audit/Backup  2 Cars + Categories  3 Customers + Blacklist  4 Bookings + availability
5 Rentals + Returns + invoice  6 Payments + Maintenance + Insurance + Reports

## Visual Studio Designer
Every form has a `.Designer.cs` file, so you can open it in the Designer and move / resize / recolour controls:
LoginForm, DashboardForm (sidebar buttons included), CarsForm, CustomersForm, BookingsForm, RentalsForm, ReturnsForm,
PaymentsForm, MaintenanceForm, InsuranceForm, UsersForm, ReportsForm, RemindersForm, AuditLogForm.
The behaviour (save, search, validation) is in the matching `.cs` file and in the base class `UI\ModuleForm.cs`.
Tip: build the project once (Ctrl+Shift+B) before opening a form in the Designer.
