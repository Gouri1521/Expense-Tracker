# Expense Tracker

Expense Tracker is a graduation minor project built as a single ASP.NET Core MVC application. It lets individual users securely record expenses, search their history, monitor monthly budgets, and understand simple spending summaries. Administrators can manage users and predefined categories without seeing private expense details.
## Main features

### User

- Secure email/password login and cookie authentication
- Active-account check on login and on every authenticated request
- Personalized dashboard with:
  - current-month and today's spending
  - record count and highest category
  - recent expenses
  - category summary and six-month trend
  - budget, remaining amount, usage percentage, and warnings
- Create, view, edit, and delete only the signed-in user's expenses
- Filter by dates, title, category, payment method, and amount range
- Sort and paginate expense results
- Create, edit, and remove one budget per month
- Update profile and change password

### Administrator

- Dashboard with aggregate user, expense, and category counts
- Search, add, edit, activate, deactivate, and remove users
- Assign `ADMIN` or `USER` role
- Main administrator protection
- Self-deactivation and self-deletion protection
- Controlled deletion of a user's expenses and budgets
- Add, edit, activate, deactivate, and delete unused categories
- Case-insensitive unique email and category validation

### Security and reliability

- Passwords hashed with ASP.NET Core `PasswordHasher<TUser>`
- Role-based `[Authorize]` attributes
- User ID taken from the authenticated claim, never from an expense form
- Ownership included in every expense read/update/delete query
- Global antiforgery validation for unsafe HTTP methods
- Post/Redirect/Get and submit-button locking to reduce duplicate submissions
- Restricted foreign keys and explicit related-data cleanup
- Optimistic concurrency tokens on editable records
- Friendly 403, 404, and 500 pages
- Production-safe exception handling with no stack traces or SQL shown to users

## Technology stack

- ASP.NET Core 8 MVC
- C# and Razor Views
- Entity Framework Core 8
- MySQL 8
- Pomelo Entity Framework Core MySQL provider
- Cookie authentication and role authorization
- Bootstrap 5, HTML5, CSS3, and JavaScript
- LINQ, dependency injection, async database access, and Data Annotations
- xUnit, EF Core InMemory, and `WebApplicationFactory` for tests

## Database design

The application uses exactly four entities:

| Entity | Purpose | Important constraints |
|---|---|---|
| `ApplicationUser` | Login, role, status, and profile data | Unique normalized email |
| `Expense` | A user's expense record | Positive `decimal(14,2)`, required user and category |
| `Category` | Administrator-managed classification | Unique normalized name |
| `MonthlyBudget` | One monthly target per user | Unique `(UserId, Year, Month)` |

Relationships are intentionally unidirectional:

```text
ApplicationUser 1 ─── * Expense * ─── 1 Category
ApplicationUser 1 ─── * MonthlyBudget
```

- `Expense.UserId -> Users.Id` uses restricted deletion.
- `Expense.CategoryId -> Categories.Id` uses restricted deletion.
- `MonthlyBudget.UserId -> Users.Id` uses restricted deletion.
- The user service removes owned expenses and budgets before deleting an allowed user.
- A category referenced by any expense cannot be deleted; it can be deactivated.

Indexes exist for normalized email, normalized category name, expense owner/date, expense category, and monthly budget uniqueness.

## Project structure

```text
ExpenseTracker.sln
├── ExpenseTracker/
│   ├── Controllers/       MVC request handling and authorization
│   ├── Data/              DbContext and runtime seed initializer
│   ├── Helpers/           Constants, claims helper, operation results
│   ├── Interfaces/        Service contracts
│   ├── Migrations/        Initial EF Core migration and model snapshot
│   ├── Models/            Four database entities and value constants
│   ├── Services/          Authentication and business rules
│   ├── ViewModels/        Forms, lists, filters, and dashboards
│   ├── Views/             Strongly typed Razor pages
│   ├── wwwroot/           Custom CSS and JavaScript
│   ├── appsettings.json
│   ├── database.sql       Generated MySQL schema script
│   └── Program.cs
└── ExpenseTracker.Tests/
    ├── Unit tests
    └── Login/authorization integration tests
```

## Required software

- Windows 10/11
- Visual Studio 2022 with the **ASP.NET and web development** workload, or the .NET 8 SDK
- MySQL Server 8.x
- Optional: MySQL Workbench

A newer .NET SDK can also build the project because the target framework remains `net8.0`.

## Local setup

### 1. Start MySQL

Ensure the MySQL Windows service is running. From an elevated PowerShell terminal:

```powershell
Get-Service -Name "MySQL*"
Start-Service -Name "MySQL80"
```

The service name may differ on your machine.

### 2. Enter the MySQL password

Open:

```text
ExpenseTracker\appsettings.json
```

Find this connection string:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=expense_tracker_db;User=root;Password=YOUR_MYSQL_PASSWORD;"
```

Replace only `YOUR_MYSQL_PASSWORD` with the password for the local MySQL `root` account. Do not put the password in any C# class, and do not commit a real password to source control.

If the password contains a JSON-special character such as a backslash, escape it according to JSON rules.

### 3. Restore packages and the EF tool

Open PowerShell in the folder containing `ExpenseTracker.sln`:

```powershell
dotnet tool restore
dotnet restore .\ExpenseTracker.sln
```

### 4. Create/update the database

Apply the included EF Core migration:

```powershell
dotnet tool run dotnet-ef database update `
  --project .\ExpenseTracker\ExpenseTracker.csproj `
  --startup-project .\ExpenseTracker\ExpenseTracker.csproj
```

Alternatively, create `expense_tracker_db` in MySQL Workbench and run [database.sql](ExpenseTracker/database.sql). The application still needs to be started once to insert the hashed seed accounts, categories, and sample expenses.

### 5. Run the application

```powershell
dotnet run --project .\ExpenseTracker\ExpenseTracker.csproj --launch-profile https
```

Open:

- `https://localhost:7187`
- fallback HTTP profile: `http://localhost:5587`

On first startup the application applies pending migrations and idempotently verifies seed data. Existing records are not duplicated.

### Visual Studio

1. Open `ExpenseTracker.sln`.
2. Right-click the `ExpenseTracker` project and choose **Set as Startup Project**.
3. Update `ExpenseTracker\appsettings.json` with the MySQL password.
4. Build the solution.
5. Press `F5`.

## Demo credentials

| Account | Email | Password | Role |
|---|---|---|---|
| Main administrator | `admin@expensetracker.com` | `Admin@123` | `ADMIN` |
| Demo user 1 | `user1@expensetracker.com` | `User@123` | `USER` |
| Demo user 2 | `user2@expensetracker.com` | `User@123` | `USER` |

These passwords exist as seed input only. The database stores a salted, one-way password hash. Change demonstration passwords before using the project beyond a local presentation.

Eight useful categories and sample expenses for both demo users are inserted automatically.

## Typical workflows

### User workflow

1. Sign in with a demo user.
2. Review current spending on the dashboard.
3. Choose **Expenses -> Add expense**.
4. Filter or sort the expense list.
5. Set a target under **Budgets** and review the warning/progress state.
6. Update account information or password under **Profile**.

### Administrator workflow

1. Sign in as the main administrator.
2. Review aggregate statistics.
3. Add or update accounts under **Users**.
4. Deactivate an account to immediately prevent further authenticated use.
5. Manage predefined values under **Categories**.
6. Deactivate categories that already have expense history instead of deleting them.

## Running tests

The tests use an isolated in-memory database; MySQL does not need to be running.

```powershell
dotnet test .\ExpenseTracker.sln
```

The suite covers:

- successful, invalid, and inactive-user login
- cookie login and access-denied integration behavior
- admin and user role attributes
- valid and non-positive expenses
- protection from reading/updating another user's expense
- duplicate email, category, and monthly budget validation
- main administrator protection
- controlled cleanup when removing a user
- category deletion when expenses exist
- budget spending/remaining calculations
- current-month expense totals

## SQL schema script

[database.sql](ExpenseTracker/database.sql) is generated from the initial migration and includes:

- all four tables
- primary and foreign keys
- decimal precision and nullable rules
- unique constraints and indexes
- EF migration history entry

To regenerate it after adding a migration:

```powershell
dotnet tool run dotnet-ef migrations script 0 `
  --project .\ExpenseTracker\ExpenseTracker.csproj `
  --startup-project .\ExpenseTracker\ExpenseTracker.csproj `
  --output .\ExpenseTracker\database.sql
```

## Common errors and solutions

### `Access denied for user 'root'@'localhost'`

The MySQL password or username in `ExpenseTracker\appsettings.json` is incorrect. Test the same credentials in MySQL Workbench or with:

```powershell
mysql -u root -p
```

### `Unable to connect to any of the specified MySQL hosts`

Start the MySQL Windows service and verify port `3306`. If MySQL uses another port, update `Port=` in the connection string.

### `Unknown database 'expense_tracker_db'`

Run the EF `database update` command above. If the MySQL account cannot create databases, create `expense_tracker_db` manually, grant access, and run the command again.

### HTTPS certificate warning

Trust the local development certificate:

```powershell
dotnet dev-certs https --trust
```

### `dotnet-ef` not found

Run `dotnet tool restore` from the solution directory, then use `dotnet tool run dotnet-ef ...`.

### An expense category is missing from the add form

Only active categories are offered for new expenses. An administrator can reactivate it under **Categories**.

### Bootstrap styling is missing

Bootstrap and client-side validation libraries are loaded from jsDelivr CDN. Check the internet connection. Server-side validation and all security rules continue to work.

## Design decisions and limitations

- This is a monolith intended for local learning and demonstration.
- Currency is displayed with the rupee symbol; currency conversion is not implemented.
- The administrator sees only aggregate expense counts, not users' private expense rows.
- User deletion is a deliberate hard-delete workflow with controlled related-data cleanup.
- Historical expenses remain valid when a category is deactivated.
- The application does not include receipts, recurring expenses, exports, email delivery, or password-reset email.
- UI dependencies are loaded from a CDN to keep the student project small.

## Possible future enhancements

- Receipt image attachments
- CSV/PDF export
- Recurring expenses
- Email-based password reset
- Optional two-factor authentication
- Multiple currencies and locale settings
- Yearly budgets and savings goals
- More interactive charts
- Audit history for administrative changes
