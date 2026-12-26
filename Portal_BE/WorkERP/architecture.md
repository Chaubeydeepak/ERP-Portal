
---

## 📦 Project Details & Responsibilities

### 1. WorkERP.Domain
**Type:** Class Library  
**Responsibility:** Core business entities and domain logic.

Isme sirf pure domain related cheezein hoti hain. Koi bhi external dependency nahi hoti.

**Contains:**
- Entities (User, Task, Meeting, Role, etc.)
- Enums (WorkTaskStatus, Priority, etc.)
- Domain Interfaces (optional)
- Value Objects (agar zarurat pade)

**References:**  
→ Kisi bhi project ko reference **nahi** karta (sabse independent layer)

---

### 2. WorkERP.Shared
**Type:** Class Library  
**Responsibility:** Common helpers, constants, and utility classes jo multiple layers use karte hain.

**Contains:**
- Constants
- Helper methods
- Common Result/Response classes
- Extension methods

**References:**  
→ Kisi ko reference nahi karta

---

### 3. WorkERP.Application
**Type:** Class Library  
**Responsibility:** Business logic, use cases, services, aur DTOs.

Yeh layer Domain ko use karti hai lekin Infrastructure ke baare mein kuch nahi jaanti.

**Contains:**
- Interfaces (ITaskService, IAuthService, etc.)
- Service implementations (business logic)
- DTOs (Data Transfer Objects)
- Mapping profiles (agar AutoMapper use karein)
- Validators (FluentValidation)

**Project References:**
- `WorkERP.Domain`
- `WorkERP.Shared`

---

### 4. WorkERP.Infrastructure
**Type:** Class Library  
**Responsibility:** Data access, external services, aur technical implementations.

Yahan Entity Framework, JWT generation, Email service, File storage etc. aate hain.

**Contains:**
- `ApplicationDbContext` (Entity Framework)
- Repositories
- JWT Token Service
- Email Service
- File Storage Service
- Identity related classes

**Project References:**
- `WorkERP.Domain`
- `WorkERP.Application`   ← Interfaces implement karne ke liye
- `WorkERP.Shared`

---

### 5. WorkERP.API
**Type:** ASP.NET Core Web API  
**Responsibility:** Entry point of the application. Controllers, Middleware, Configuration.

Yeh layer sirf HTTP requests handle karti hai aur Application layer ke services ko call karti hai.

**Contains:**
- Controllers
- Middlewares (Exception handling, Logging etc.)
- Program.cs (Dependency Injection + Pipeline)
- appsettings.json

**Project References:**
- `WorkERP.Application`
- `WorkERP.Infrastructure`
- `WorkERP.Shared`

> **Note:** API layer directly Domain ko reference nahi karti. Hamesha Application layer ke through kaam hota hai.

---

## 🔗 Dependency Flow (Important)

```
API            -> Application, Infrastructure, Shared
Infrastructure -> Application, Domain, Shared
Application    -> Domain, Shared
Domain         -> (nothing)
Shared         -> (nothing)
```



**Rules:**
- Domain kisi pe depend nahi karta
- Application sirf Domain + Shared pe depend karta hai
- Infrastructure Application ke interfaces ko implement karta hai
- API sabse upar hai aur Infrastructure + Application ko use karti hai

---

## 🗂️ Folder Structure Inside Projects

```
WorkERP.API/             Controllers, Authorization, Program.cs, appsettings.json
WorkERP.Application/     Interfaces, Common, Features/Auth, Users, Roles, Projects, Tasks, AuditLogs
WorkERP.Domain/          Entities, Enums
WorkERP.Infrastructure/  Data (DbContext, Migrations, Seed, Auditing), Identity, Email
WorkERP.Shared/          Constants, Results, Helpers
```


---

## 🚀 Future Features (Planned)

- Task Management (CRUD + Filters + Assignment)
- Calendar & Meetings (with Meet links)
- ✅ Role Based Access Control (Admin can manage permissions)
- ✅ JWT + Refresh Token Authentication
- Notifications
- Dashboard & Reports
- Azure SQL Database deployment (Free Tier)
- React Frontend

---

## 📝 Development Guidelines

- Hamesha **Clean Architecture** principles follow karenge
- Business logic kabhi bhi Controller mein nahi likhenge
- Har feature ke liye pehle Interface → phir Implementation
- Secrets kabhi bhi `appsettings.json` mein commit nahi karenge
- Har major change pe meaningful commit message

---

## 🧑‍💻 Getting Started (Local)

1. Clone the repository
2. Open `WorkERP.sln` in Visual Studio 2022
3. Set `WorkERP.API` as Startup Project
4. Update connection string in `appsettings.json`
5. Set the secrets and create the database (see `backend-guide.md`, section 6)
6. Run the project

---

**Maintained by:** Deepak Kumar Chaubey  
**Repository:** [Your GitHub Repo Link]

## Frontend

The React app is in `Portal_FE/`. The browser calls `/gw/...`; the proxy (Vite in development, nginx after deployment) sends it to `/api/...`. The list is in `Portal_FE/gateway.ts`.

### Login in the browser

- The access token is held in memory; the refresh token is in an HttpOnly cookie set by the API.
- `api/client.ts` adds the access token, and after a `401` refreshes once and repeats the request.
- `features/auth/AuthProvider.tsx` holds the login state; `RequireAuth` protects the pages.
