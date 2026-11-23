# Live Employee Management demo

**Open the demonstration:** https://dhanish-employee-demo.onrender.com/

Click **Enter employee demo** on the homepage. This signs into an intentionally public demonstration account through a CSRF-protected form and opens the employee directory. From there, add a fictional employee, inspect details, edit/search the entry, and delete that same test record.

Manual login is also available:

| Field | Public demo value |
|---|---|
| Email | `demo@employees.example` |
| Password | `Demo@Employees2026!` |

These are deliberately public fixture credentials, not personal credentials. The demo account cannot change its account settings; public registration is unavailable in demo mode. Normal ASP.NET Core Identity configuration remains separate when demo mode is disabled.

## Demo configuration and data

- Render **Free** Docker web service, with `DEMO_MODE=true`.
- Optional SQLite demo database with five fictional employee records and salaries. The normal local SQL Server path is retained.
- Visitors share the editable sample records. Changes reset on Render service restart, redeploy or idle spin-down. Do not enter personal employee information.
- A sleeping free instance may need time to start after the first request. This is a resettable interview demonstration rather than durable production hosting.

## Verified at the public HTTPS URL on 23 November 2026

**15 of 15 focused HTTP checks passed:** health/demo status, anonymous directory authentication guard, homepage/demo entry, missing-CSRF rejection, one-click sign-in, seeded employees, create, details, edit, search, invalid email/salary rejection, delete, blocked account management, blocked registration, and manual login using the published demo credentials.

The temporary employee created during these checks was deleted. These checks are not a load test or production security certification.

## Local demo command

With the .NET 8 SDK installed, run from the repository root in PowerShell:

```powershell
$env:DEMO_MODE = "true"
dotnet run --project ./EmployeeManagementSystem/EmployeeManagementSystem.csproj --no-launch-profile --urls http://127.0.0.1:18222
```

Open http://127.0.0.1:18222/. The demo schema, records and confirmed public demo account are initialized automatically. `DEMO_DB_PATH` may select another writable SQLite file; the default is the operating system's temporary directory.

For normal SQL Server operation, leave `DEMO_MODE` unset/false, configure `ConnectionStrings:DefaultConnection`, and apply the included SQL Server migrations. Original confirmed-account sign-in rules remain enabled outside demo mode; real account/email configuration must be supplied for that environment.
