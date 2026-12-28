# WorkERP Backend Guide

A step-by-step explanation of what the backend contains, how the parts connect, and what has changed so far.

---

## 1. The five projects

| Project | Job | References |
|---|---|---|
| `WorkERP.Domain` | The core things of the business: entities and enums | nothing |
| `WorkERP.Shared` | Common constants and helpers (empty for now) | nothing |
| `WorkERP.Application` | Business logic, service interfaces, DTOs (empty for now) | Domain, Shared |
| `WorkERP.Infrastructure` | Technical work: database, later JWT and email | Domain, Application, Shared |
| `WorkERP.API` | Entry point: controllers, `Program.cs`, settings | Application, Infrastructure, Shared |

A **reference** means "this project may use the classes of that project". References point inwards, towards `Domain`. So `Domain` knows nothing about SQL Server or HTTP, and you could change the database without rewriting your business classes.

The planned path of a request, once features exist:

```
Browser / Swagger
  -> Controller            (API)
  -> Service               (Application interface)
  -> ApplicationDbContext  (Infrastructure)
  -> SQL Server
```

---

## 2. Which class inherits from which

**Inheritance** (`class A : B`) means A gets everything B has.

```
BaseEntity (abstract)          Id, CreatedAt, UpdatedAt, IsDeleted
 |-- User
 |-- Role
 |-- Permission
 '-- RefreshToken

(no base class)
 |-- UserRole                  links a User and a Role
 '-- RolePermission            links a Role and a Permission

DbContext (from EF Core)
 '-- ApplicationDbContext

Migration (from EF Core)
 '-- InitialCreate

ControllerBase (from ASP.NET Core)
 |-- ApiControllerBase (abstract)
 |    |-- UsersController
 |    '-- RolesController
 '-- AuthController
```

- `BaseEntity` is **abstract**: you cannot create it on its own. It only holds the columns that several tables share, so you write them once.
- `UserRole` and `RolePermission` do not use `BaseEntity`. They are link tables, and each is identified by its two IDs together.

---

## 3. The tables and how they relate

```
User --< UserRole >-- Role --< RolePermission >-- Permission
 |
 '--< RefreshToken
```

`--<` means "one to many".

- One user can have many roles, and one role can belong to many users. `UserRole` holds each pair.
- One role can have many permissions, and `RolePermission` holds each pair.
- One user can have many refresh tokens.

In C#, a property such as `public ICollection<UserRole> UserRoles` or `public User User` is a **navigation property**. It lets you move from one object to its related objects. `public Guid UserId` is the **foreign key**, the column that is really stored.

---

## 4. ApplicationDbContext: the bridge to the database

File: `WorkERP.Infrastructure/Data/ApplicationDbContext.cs`

It inherits from `DbContext`, the EF Core class that knows how to query and save.

| Part | What it does |
|---|---|
| Constructor with `DbContextOptions` | Receives the settings (which database) and passes them to `DbContext` with `: base(options)` |
| `DbSet<User> Users` and the others | Each one stands for a table |
| `OnModelCreating` | Rules for the tables: keys, relations, lengths, indexes, filters |
| `SaveChanges` / `SaveChangesAsync` overrides | Set `UpdatedAt` on every changed row before saving |

Rules inside `OnModelCreating`:

- **Composite key:** `UserRole` is identified by `UserId` + `RoleId`, so the same pair cannot be added twice.
- **Max length:** for example `Email` is `nvarchar(256)`. SQL Server cannot index an `nvarchar(max)` column.
- **Unique index:** two active users cannot have the same email. Role and permission names work the same way. Refresh tokens are always unique.
- **Query filter:** rows with `IsDeleted = true` are hidden from queries automatically. This is called **soft delete**.

Note: soft delete is only a flag that your code sets. Calling `Remove()` still deletes the row for real.

---

## 5. Dependency Injection (DI)

### The idea

A class should not create the things it needs. It asks for them in its constructor, and ASP.NET Core creates and passes them.

### Where it is set up

`WorkERP.Infrastructure/DependencyInjection.cs`:

```csharp
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

    services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

    return services;
}
```

- `static class` + `this IServiceCollection` makes an **extension method**, so you can write `builder.Services.AddInfrastructure(...)`.
- `AddDbContext` tells the DI container how to build `ApplicationDbContext`.
- Its lifetime is **scoped**: one object per HTTP request.

`WorkERP.API/Program.cs` calls it with one line:

```csharp
builder.Services.AddInfrastructure(builder.Configuration);
```

### How it will be used

A class asks for what it needs like this (shortened example; the real services are in section 9):

```csharp
public class UserService
{
    private readonly ApplicationDbContext _db;

    public UserService(ApplicationDbContext db)   // DI passes it in
    {
        _db = db;
    }
}
```

---

## 6. How the database gets connected

1. You start the API. `launchSettings.json` sets `ASPNETCORE_ENVIRONMENT=Development`.
2. ASP.NET Core reads `appsettings.json`, which holds the connection string. In Development it also reads `appsettings.Development.json`, if that file exists, and its values override the first.
3. `Program.cs` calls `AddInfrastructure`, which reads `ConnectionStrings:DefaultConnection`.
4. `UseSqlServer(connectionString)` stores it in the options of the context.
5. The connection is opened only when a query or save actually runs. EF Core closes it afterwards.

The connection string:

```
Server=.\SQLEXPRESS;Database=WorkERPDb;Trusted_Connection=True;TrustServerCertificate=True
```

| Part | Meaning |
|---|---|
| `Server=.\SQLEXPRESS` | `.` is this computer (same as `localhost`), `SQLEXPRESS` is the instance name |
| `Database=WorkERPDb` | The database to use |
| `Trusted_Connection=True` | Log in with your Windows account, so no password is stored |
| `TrustServerCertificate=True` | Accept the local server's self-signed certificate |

`appsettings.json` is pushed to GitHub, so a clone already has the connection string. The string has no password because it uses your Windows login. **Never commit a password in this file.**

### Running on another computer

1. Install the .NET 8 SDK and SQL Server, then clone the repository.
2. In `WorkERP.API/appsettings.json`, change `Server` (and the login details if needed).
3. From the folder that contains `WorkERP.sln`, run:

```
dotnet tool restore
dotnet ef database update -p WorkERP.Infrastructure -s WorkERP.API
```

No new files are needed. The second command creates the database and its tables.

4. Set the two secrets, then run the API:

```
dotnet user-secrets set "Jwt:Key" "<random text, at least 32 characters>" --project WorkERP.API
dotnet user-secrets set "Seed:AdminPassword" "<your password>" --project WorkERP.API
```

**To see the tables** in your SQL tool: connect to `localhost\SQLEXPRESS` and set Database Name to `WorkERPDb` (not `master`).

---

## 7. Migrations: how C# classes became tables

A **migration** is a C# file that describes a change to the database.

```
Entity classes + OnModelCreating
  -> "migrations add"  writes the migration files
  -> "database update" runs them on SQL Server
  -> tables
```

Files in `WorkERP.Infrastructure/Data/Migrations/`:

| File | Purpose |
|---|---|
| `..._InitialCreate.cs` | `Up()` applies the change, `Down()` reverses it |
| `..._InitialCreate.Designer.cs` | Extra information used by EF Core |
| `ApplicationDbContextModelSnapshot.cs` | The current model, used to find what changed next time |

The database also has a table `__EFMigrationsHistory`, which records the migrations already applied.

Commands, run from the folder that contains `WorkERP.sln`:

```
dotnet tool restore
dotnet ef migrations add <Name> -p WorkERP.Infrastructure -s WorkERP.API -o Data/Migrations
dotnet ef database update -p WorkERP.Infrastructure -s WorkERP.API
```

- `-p` is the project where migration files are kept.
- `-s` is the startup project, where the settings and `Program.cs` are.

---

## 8. Roles, permissions and the first admin

Access is checked by **permission**, not by role name:

```
User -> Role -> Permissions (Tasks.Create, Tasks.ViewAll, ...)
```

| Role | Access |
|---|---|
| Admin | Everything. It has no permission rows; the permission check always allows Admin |
| Manager | All task, meeting and project permissions, plus `Users.View`. Cannot add or change users or roles |
| Employee | `Tasks.View`, `Tasks.Create`, `Tasks.Update`, `Meetings.View`, `Projects.View` |

Two kinds of seeding:

| What | File | When it runs |
|---|---|---|
| Roles and permissions | `Data/Seed/RolePermissionSeed.cs` (`HasData`) | With a migration, during `database update` |
| First admin | `Data/Seed/AdminSeeder.cs` | When the API starts and no admin exists |

The admin password is never written in the project. Set it once on each computer:

```
dotnet user-secrets set "Seed:AdminPassword" "<your password>" --project WorkERP.API
```

The email is `Seed:AdminEmail` in `appsettings.json`. The password is stored only as a BCrypt hash. User secrets are read only in Development.

**To change what a role can do:** edit the lists in `RolePermissionSeed.cs`, then add a migration and run `database update`. The role APIs (section 10) change it directly in the database.

Also added: names of roles and permissions in `WorkERP.Shared/Constants`, and the column `MustChangePassword` on `Users`.

---

## 9. Login and tokens

### Two tokens

| Token | Lives | Purpose | Stored in database |
|---|---|---|---|
| Access token (JWT) | 15 minutes | Sent with every request. Holds your id, email, roles and permissions | No |
| Refresh token | 7 days | Gets a new pair of tokens without the password | Only its SHA-256 hash |

The access token is signed with `Jwt:Key`. Anyone can read what is inside it, but nobody can change it without the key. So never put secrets in it.

### Endpoints

| Method and URL | Needs access token | What it does |
|---|---|---|
| `POST /api/auth/login` | No | Email and password in. Access token in the body, refresh token in a cookie |
| `POST /api/auth/refresh` | No | No body: reads the cookie and returns a new pair. The old refresh token stops working |
| `POST /api/auth/logout` | No | Cancels the refresh token and deletes the cookie. The access token still works until it expires |
| `POST /api/auth/change-password` | Yes | Changes the password and logs out other sessions |
| `GET /api/auth/me` | Yes | Shows what is inside your token |

### What happens during login

```
AuthController.Login
  -> LoginRequestValidator        checks the input
  -> AuthService.LoginAsync       (Application)
       -> IApplicationDbContext   finds the user
       -> IPasswordHasher         compares with the BCrypt hash
       -> ITokenService           creates both tokens
       -> saves the refresh token hash
  <- AuthResponse
  -> AuthController               puts the refresh token in the cookie
  <- SessionResponse              access token only
```

### The refresh token cookie

The cookie `workerp_refresh` is written in `Authorization/RefreshTokenCookie.cs`.

| Setting | Effect |
|---|---|
| `HttpOnly` | JavaScript cannot read it, so an injected script cannot steal it |
| `Secure` | Sent only over HTTPS (browsers also allow `http://localhost`) |
| `SameSite=Strict` | Not sent with requests that start on another site (protects against CSRF) |

The frontend and the API must be reached through the same address (the `/gw` proxy). Behind a proxy the real client IP arrives in `X-Forwarded-For`; by default it is trusted only from a proxy on the same computer. A proxy on another machine must be added to `ForwardedHeadersOptions.KnownProxies`, or all users share one rate limit.

### Why the interfaces

`AuthService` lives in `Application`, which cannot see `Infrastructure`. So `Application` declares what it needs (`IApplicationDbContext`, `IPasswordHasher`, `ITokenService`) and `Infrastructure` provides it. DI joins them:

| Asked for | Given | Lifetime |
|---|---|---|
| `IAuthService` | `AuthService` | scoped |
| `IApplicationDbContext` | `ApplicationDbContext` | scoped |
| `IPasswordHasher` | `PasswordHasher` | singleton (one for the whole app) |
| `ITokenService` | `TokenService` | singleton |

Each of these classes **implements** its interface, written the same way as inheritance: `class AuthService : IAuthService`.

### Protection

- 5 wrong passwords lock the account for 15 minutes. The answer carries `attemptsLeft` or `lockedSeconds`. Unknown and inactive emails are counted the same way (in memory), so the answers do not show which emails exist.
- Per IP address and per minute: at most 10 login or change-password requests, and 60 refresh requests (every page reload is one refresh).
- A refresh token that is used twice cancels all of that user's sessions.
- While `MustChangePassword` is true, the token carries no roles or permissions.
- Every action needs a valid access token unless it has `[AllowAnonymous]` (see section 10).

### Try it in Swagger

1. Run the API with the `http` profile. Swagger opens at `http://localhost:5083/swagger`.
2. Call `login` with your admin email and password.
3. Copy `accessToken`, click **Authorize** and paste it (without the word Bearer).
4. Call `me`.

## 10. Permission check and admin APIs

### How a permission is checked

```
[Authorize(Policy = PermissionNames.UsersCreate)]
  -> the policy "Users.Create" (API/Authorization/PermissionPolicies.cs)
  -> passes if the token has role Admin, or a permission claim "Users.Create"
```

No token gives `401` (who are you?). A token without the permission gives `403` (not allowed).

### Endpoints

| Method and URL | Permission |
|---|---|
| `GET /api/users`, `GET /api/users/{number}` | `Users.View` |
| `POST /api/users` | `Users.Create` |
| `PUT /api/users/{number}` | `Users.Update` |
| `POST /api/users/{number}/reset-password` | `Users.Update` |
| `PUT /api/users/{number}/roles` | `Roles.Manage` |
| `DELETE /api/users/{number}` | `Users.Delete` |
| `GET /api/roles`, `GET /api/roles/permissions` | `Roles.View` |
| `PUT /api/roles/{id}/permissions` | `Roles.Manage` |

### Safety rules

- Only an Admin can create, change or delete an Admin account, or give the Admin role.
- You cannot delete or deactivate yourself.
- The last active Admin cannot be removed.
- The Admin role cannot be edited.

### When a change takes effect

Permissions are inside the access token, so a change applies when the user gets a new token. After a role permission change, a delete or a deactivation, an old access token keeps working for up to 15 minutes.

### Result

A service returns a `Result` (`Shared/Results`) instead of throwing. `ApiControllerBase.ToProblem` turns it into `400`, `403`, `404` or `409`.

### Note about seed data

The API changes role permissions in the database, while `RolePermissionSeed.cs` holds only the starting values. If you later add a link in the seed file that was already added through the API, the migration fails with a duplicate key.

### Try it in Swagger

1. Log in as Admin and click **Authorize**.
2. `POST /api/users` with:

```json
{ "fullName": "Test Manager", "email": "manager@workerp.local", "temporaryPassword": "Temp-Pass-123", "roles": ["Manager"] }
```

3. Log in as that user, call `change-password`, then authorize with the new access token.
4. `GET /api/users` works, `POST /api/users` gives `403`.

### Secure by default

These rules are in `API/Authorization/AccessPolicies.cs`:

| Situation | Who can call the endpoint |
|---|---|
| No `[Authorize]` at all (`FallbackPolicy`) | Logged in, with their own password |
| `[Authorize]` (`DefaultPolicy`) | Logged in, with their own password |
| `[Authorize(Policy = PermissionNames.X)]` | Admin, or a token with permission `X` |
| `[Authorize(Policy = PolicyNames.AllowTemporaryPassword)]` | Any logged-in user |
| `[AllowAnonymous]` | Everyone: `login`, `refresh`, `logout` |

A temporary password puts the claim `must_change_password` in the token.

### Error handling

`AddProblemDetails()` and `UseExceptionHandler()` in `Program.cs` catch every unexpected error. The caller gets a `500` with a general message and a `traceId`. The full error is written to the API log.

## 11. How services are registered, and how to add a new one

### Where registration happens

`Program.cs` does not list the services one by one. It calls one method per layer:

```
Program.cs
 |-- AddApplication()      -> WorkERP.Application/DependencyInjection.cs
 |     |-- IAuthService   = AuthService
 |     |-- IUserService   = UserService
 |     |-- IRoleService   = RoleService
 |     '-- all validators
 |
 '-- AddInfrastructure()   -> WorkERP.Infrastructure/DependencyInjection.cs
       |-- ApplicationDbContext, IApplicationDbContext
       |-- IPasswordHasher = PasswordHasher
       |-- ITokenService   = TokenService
       '-- JWT authentication
```

`services.AddScoped<IAuthService, AuthService>();` means: "when a class asks for `IAuthService`, give it an `AuthService`".

### What happens when a request arrives

```
POST /api/auth/login
  -> ASP.NET Core needs an AuthController
       its constructor asks for IAuthService
  -> registered: AuthService
       its constructor asks for IApplicationDbContext, IPasswordHasher, ITokenService
  -> all three are registered, so they are created (or reused) and passed in
  -> AuthController is ready, and Login() runs
```

### Adding a new feature (example: tasks)

The task feature (section 12) was built in this order.

```
1. Domain          Entities/TaskItem.cs                     what is stored
2. Infrastructure  ApplicationDbContext: DbSet and rules    how it is stored
3. Application     Interfaces/IApplicationDbContext: DbSet  so services can use it
4. Infrastructure  new migration + database update          create the table
5. Application     Features/Tasks/  models, validators,
                   ITaskService, TaskService                business logic
6. Application     DependencyInjection.cs: one line         register the service
7. API             Controllers/TasksController.cs           endpoints
8. Documents       update the .md files
```

Step 6 is this line:

```csharp
services.AddScoped<ITaskService, TaskService>();
```

`Program.cs` does not change. Validators do not need a line, because `AddValidatorsFromAssembly` finds them.

### Which `DependencyInjection.cs` to use

| The service does | Interface | Class | Register in |
|---|---|---|---|
| Business logic | Application | Application | `Application/DependencyInjection.cs` |
| Talks to something outside (database, email, files) | Application | Infrastructure | `Infrastructure/DependencyInjection.cs` |

### Lifetimes

| Method | A new object is created | Use for |
|---|---|---|
| `AddScoped` | once per request | services that use the database |
| `AddSingleton` | once for the whole app | classes that keep no request data, such as `PasswordHasher` |
| `AddTransient` | every time it is asked for | small, short-lived helpers |

A singleton must not ask for a scoped service in its constructor.

### If you forget to register

The build succeeds, but the request fails with:

```
Unable to resolve service for type 'ITaskService' while attempting to activate 'TasksController'
```

The fix is the line in step 6.

## 12. Projects and tasks

### Tables

```
Project --< Tasks >-- User (created by)
                 >-- User (assignee)
Project --< ProjectMembers >-- User
```

`TaskItem` is stored in the table `Tasks`. `Number` is given by the database and shown as `WERP-1`, `WERP-2`, ...

### Endpoints

| Method and URL | Permission |
|---|---|
| `GET /api/projects`, `GET /api/projects/{number}` | `Projects.View` |
| `POST`, `PUT`, `DELETE /api/projects` | `Projects.Manage` (delete: Admin only) |
| `GET /api/projects/{number}/members` | `Projects.View` |
| `PUT /api/projects/{number}/members` | `Projects.Manage`, body `{ "userNumbers": [2, 3] }` |
| `GET /api/users/options` | `Tasks.Assign`: the people you may assign to |
| `GET /api/tasks`, `GET /api/tasks/{number}` | `Tasks.View` |
| `POST /api/tasks` | `Tasks.Create` |
| `PUT /api/tasks/{number}` | `Tasks.Update` |
| `DELETE /api/tasks/{number}` | `Tasks.Delete` |

### Rules

| | Admin | Manager | Employee |
|---|---|---|---|
| Projects seen | all | where they are a member | where they are a member |
| Tasks seen | all | all tasks of those projects, and their own | only their own (created or assigned) |
| Can assign to | anyone | employees and themselves | themselves |
| Project members | adds anyone | adds and removes employees | - |
| Delete a project | yes | no | no |

- Hidden projects and tasks give `404`. With `Tasks.ViewAll` means "all tasks of my projects"; only an Admin sees everything.
- A project task can be assigned only to a member of the project or to an Admin. This is checked when the assignee or project changes, so older tasks can still be edited.
- Whoever creates a project (other than an Admin) becomes its member.
- Without `Tasks.Assign`, a new task is assigned to you and you cannot change the assignee.
- A new task starts as `Todo`. `CompletedAt` is filled when the status becomes `Done`, and cleared if it changes again.
- `PUT` replaces the task: send every field.
- A project with tasks cannot be deleted.

The visibility rules are in `ProjectAccess.VisibleProjects` and `TaskService.VisibleTo`.

### Values

| Field | Values |
|---|---|
| `status` | `Todo`, `InProgress`, `Done`, `Blocked`, `Cancelled` |
| `priority` | `Low`, `Medium`, `High`, `Critical` |
| `type` | `Bug`, `Feature`, `Improvement`, `Research`, `General` |

### Try it in Swagger

Log in again first, so your token is new. Then call `POST /api/projects`:

```json
{ "name": "Office", "description": "Office work" }
```

The answer contains `number` (the first project is `101`). Then call `POST /api/tasks`:

```json
{ "title": "Prepare report", "priority": "High", "dueDate": "2027-01-05", "projectNumber": 101 }
```

### Short numbers

Every user, project and task has two ids:

| | Example | Used for |
|---|---|---|
| `Id` (GUID) | `7A76E80A-...` | Relations inside the database |
| `Number` | `101` | URLs, requests and responses |

The database gives the number automatically. Projects start at 101, users and tasks at 1. A number is never reused, and there can be gaps. Roles still use their GUID in the URL.

A number is easy to guess, so it is never the protection: the permission and visibility checks are.

### Paging and speed

List endpoints return one page:

```
GET /api/tasks?page=2&pageSize=20
{ "items": [ ... ], "page": 2, "pageSize": 20, "totalCount": 45 }
```

The default page size is 20 and the largest is 100. The queries use `Select`, so SQL Server returns only the columns in the response. `Number` has a unique index.

## 13. Who changed what

### Two levels

| Level | Where | Answers |
|---|---|---|
| Columns on every main table | `CreatedById`, `UpdatedById`, `DeletedById` and their dates | Who created it, and who changed it last |
| `AuditLogs` table | one row for every change | The full history, with old and new values |

### How it works

No service writes history. `ApplicationDbContext.SaveChanges` does it:

```
Service changes an entity and calls SaveChangesAsync
  -> AuditTrail.Capture        finds what changed, fills the "who" columns
  -> saves the data            new rows get their Number
  -> saves the AuditLogs rows
  -> commits                   one transaction: both or neither
```

The current user comes from `ICurrentUser`. The interface is in `Application`, and `API/Authorization/CurrentUser.cs` reads it from the token. At startup there is no user, so the history shows `System`.

Logged: users, projects, tasks, role assignments and role permissions. Not logged: passwords, tokens and failed login counters.

### Who can see it

The permission `Audit.View`. Admin has it automatically. It controls the history APIs and the `createdByName` / `updatedByName` fields. On tasks, `createdByName` is visible to everyone who can see the task.

| Method and URL | Returns |
|---|---|
| `GET /api/audit-logs` | All history, newest first, in pages |
| `GET /api/audit-logs/projects/{number}` | History of one project |
| `GET /api/audit-logs/tasks/{number}` | History of one task |
| `GET /api/audit-logs/users/{number}` | History of one user |

Dates in the database are in UTC. India time is UTC + 5:30.

Changes made before this feature have no "who" and no history. A change made directly in SQL is not logged.

## 14. Filters, search and My Tasks

### List filters

`GET /api/tasks` takes these optional values in the URL. All given filters must match.

| Parameter | Example | Meaning |
|---|---|---|
| `search` | `report`, `WERP-12`, `12` | Title, description or task number |
| `status` | `status=Todo&status=Blocked` | One or more statuses |
| `priority` | `High` | |
| `type` | `Bug` | |
| `projectNumber` | `101` | Tasks of one project |
| `assigneeNumber` | `2` | Tasks of one person |
| `dueFrom`, `dueTo` | `2027-01-01` | Due date range |
| `sortBy` | `Number`, `DueDate`, `Priority`, `Status` | Default `Number` |
| `desc` | `true`, `false` | Default: newest and highest first, earliest due date first |
| `page`, `pageSize` | `2`, `20` | Paging |

Filters are applied after the visibility rule, so they never show a task you may not see.

### My Tasks

Open tasks (not `Done` or `Cancelled`) assigned to you, earliest due date first.

| Method and URL | Returns |
|---|---|
| `GET /api/tasks/my` | All of them |
| `GET /api/tasks/my?view=Today` | Due today |
| `GET /api/tasks/my?view=Overdue` | Due date passed |
| `GET /api/tasks/my?view=Upcoming` | Due in the next 7 days |
| `GET /api/tasks/my?view=NoDate` | Without a due date |
| `GET /api/tasks/my/summary` | The count of each, for a dashboard |

"Today" uses `App:TimeZone` in `appsettings.json` (`Asia/Kolkata`).

### How the query is built

`Features/Tasks/TaskQueries.cs` adds one step at a time, and SQL Server runs a single query at the end:

```
VisibleTo(actor) -> Filter(filter) -> Sort(...) -> Select -> Skip/Take
```

## 15. Emails

### Which mails are sent

| When | Mail contains |
|---|---|
| A user is created | Role, login ID, temporary password, login URL |
| An admin resets a password | Login ID, new temporary password, login URL |
| A user's roles change | Old and new role, login URL |

Mails go to the user's login email, from `Email:SenderEmail`.

### How it works

```
UserService -> IAccountEmails        writes the mail into the EmailMessages table (the outbox)
            -> SaveChangesAsync      the user and the mail are saved together
EmailSenderService                   every 10 seconds, sends waiting mails with MailKit
```

The request does not wait for the mail server. A failed mail is tried again, up to 5 times. The body is encrypted while it waits and removed after sending.

### Setting up Gmail (once per computer)

1. In the Google account of the sender, turn on **2-Step Verification**.
2. Open `https://myaccount.google.com/apppasswords`, create an app password and copy the 16 characters.
3. From the folder that contains `WorkERP.sln`:

```
dotnet user-secrets set "Email:Password" "<app password>" --project WorkERP.API
```

4. Restart the API.

Use the app password, not the normal Gmail password. Without it, mails wait in the outbox and are sent after you set it.

### Checking problems

```sql
SELECT Id, ToEmail, Subject, SentAt, Attempts, LastError FROM EmailMessages ORDER BY Id DESC
```

After 5 failures a mail is given up. Reset the user's password to send a new one.

### Before going live

- Set `Email:LoginUrl` to the real address. `localhost` opens only on your own computer.
- The encryption keys are stored on the computer. On a cloud server, keep them in shared storage, or waiting mails cannot be read after a new deployment.

## 16. Change log

### 25 December 2026

| # | Change | Why |
|---|---|---|
| 1 | Kept a single git repository (`ERP-Portal`) and restored the code on GitHub | There were two repositories, and the latest commit on GitHub had removed the code |
| 2 | Renamed `TaskStatus` to `WorkTaskStatus` | .NET already has a `TaskStatus`, which causes an "ambiguous reference" error |
| 3 | Renamed the projects to `WorkERP.Application` and `WorkERP.Infrastructure` | To match the documents and namespaces |
| 4 | Removed `Extensions.FluentValidation.Br`, updated FluentValidation to 12.2.0 | The removed package was for Brazilian validations |
| 5 | Added lengths, unique indexes, query filters and automatic `UpdatedAt` | Correct and safe data |
| 6 | Added `DependencyInjection.cs` and called it in `Program.cs` | Register the database context |
| 7 | Added the connection string to `appsettings.json` | Tell the app which database to use, and work after a clone |
| 8 | Installed the `dotnet-ef` tool (`.config/dotnet-tools.json`) | To run migration commands |
| 9 | Created and applied `InitialCreate` | Create the database and tables |
| 10 | Added roles, permissions and the first admin seeder (migration `SeedRolesAndPermissions`) | Needed before login |
| 11 | Added login, JWT, refresh tokens, logout, password change and lockout (migration `AddLoginLockout`) | Only known users can use the API |
| 12 | Added permission policies, user APIs and role APIs | The Admin manages users and access |
| 13 | Updated the project documents | Keep them in step with the code |
| 14 | Login required by default, temporary passwords blocked, global error handling | Safe even if a new endpoint has no `[Authorize]` |
| 15 | Added projects and tasks (migration `AddProjectsAndTasks`) | First main feature |
| 16 | Short numbers for users, projects and tasks; paged lists (migration `AddShortNumbers`) | Easier URLs and fast lists |
| 17 | Added who-columns, audit history and `Audit.View` (migration `AddAuditTrail`) | Know who did what |
| 18 | Task filters, search, sorting and My Tasks | Find work quickly |
| 19 | Account mails through an outbox (migration `AddEmailOutbox`) | Users get their login details |

### 26 December 2026

| # | Change | Why |
|---|---|---|
| 20 | Refresh token moved to an HttpOnly cookie; `refresh` and `logout` take no body; separate refresh rate limit; `X-Forwarded-For` | Safe login from the React app |
| 21 | React login, forced password change, automatic token refresh and protected pages | Frontend step 2 |
| 22 | Fixed paging: the controller parameter `page` is now `paging` | With `?page=2` the API always returned page 1 |
| 23 | Dashboard with task counts, lists and a responsive layout | Frontend step 3 |
| 24 | Users screen with role assignment | Frontend step 4 |
| 25 | One role per user (validators and UI); wider sidebar | Simpler to understand and manage |
| 26 | `GET /api/users/options` (needs `Tasks.Assign`): number and name of active users | For the "Assign to" dropdown |
| 27 | Projects and Tasks screens | Frontend step 5 |
| 28 | Login shows attempts left and a lock countdown; unknown emails behave like real ones | Users can see why login fails |
| 29 | Frontend reloads when another tab logged in as a different user; clear message for 403 | One cookie is shared by all tabs, so a tab could act as another user |
| 30 | Project members (migration `AddProjectMembers`); visibility by membership; a manager assigns only to employees; only an Admin deletes projects | Each person sees and assigns only what is theirs |

---

## 17. Not built yet

- Search and filters for users and projects
- Comments, activity history, subtasks, tags and attachments
- Meetings and calendar
