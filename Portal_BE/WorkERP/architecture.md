# WorkERP Architecture

Backend: Clean Architecture (5 projects). Frontend: React, feature-based folders.


---

## 📦 Project Details & Responsibilities

### 1. WorkERP.Domain
**Type:** Class Library  
**Responsibility:** Core business entities and domain logic.

Isme sirf pure domain related cheezein hoti hain. Koi bhi external dependency nahi hoti.

**Contains:**
- Entities (User, Role, Project, TaskItem, etc.)
- Enums (WorkTaskStatus, Priority, etc.)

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
- JWT Token Service
- Email Service
- Password hashing, audit trail, email outbox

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
- Authorization policies, refresh token cookie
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

## 🗺️ Poora system

```
Browser (React, :5173)
   |  /gw/...                      wrapper API names (Portal_FE/gateway.ts)
   v
Proxy (Vite in development, nginx after deployment)
   |  /api/...
   v
ASP.NET Core API (:7071)  --->  SQL Server (WorkERPDb)
   |
   v
Background email sender  --->  SMTP (Gmail)
```

---

## 🗂️ Backend folders

```
WorkERP.API/             Controllers, Authorization, Program.cs, appsettings.json
WorkERP.Application/     Interfaces, Common, Features/Auth, Users, Roles, Projects, Tasks, AuditLogs
WorkERP.Domain/          Entities, Enums
WorkERP.Infrastructure/  Data (DbContext, Migrations, Seed, Auditing), Identity, Email
WorkERP.Shared/          Constants, Results, Helpers
```

### Kaun kya dekhta hai

Project ke members `ProjectMembers` table mein hain. Admin sab dekhta hai; Manager apne projects ke saare tasks; Employee sirf apne. Ye rules `ProjectAccess` aur `TaskService` mein hain.

### Request ka rasta

```
Middleware (errors, rate limit, authentication, authorization)
  -> Controller        input validate karna, service bulana
  -> Service           business rules, permission ke hisab se data
  -> DbContext         save + audit history ek transaction mein
  <- Result / DTO
```

---

## ⚛️ Frontend folders (`Portal_FE/src`)

```
app/          providers, router
api/          Axios instance, session (token), error messages
components/   saajha UI: Button, TextField, SelectField, Drawer, Pagination ...
hooks/        useApiMutation, useDebounced
layouts/      AppLayout, Sidebar, TopBar, AuthLayout
features/
  auth/       login, password change, login state, protected routes
  dashboard/  tiles aur meri task list
  tasks/      task list, filters, form
  projects/   project list aur form
  users/      user list aur forms
```

Ek feature ke andar: `api.ts` (server calls), `queries.ts` (cache), `schemas.ts` (form rules), `types.ts`, `components/`, `pages/`.

```
Page -> Component -> queries.ts (TanStack Query) -> api.ts -> api/client.ts (Axios) -> /gw/...
```

| State | Kahan |
|---|---|
| Server data | TanStack Query |
| Filters, page, chuna view | URL |
| Panel khula / band | `useState` |
| Logged-in user | Context (`AuthProvider`) |

### Login in the browser

- Access token memory mein; refresh token HttpOnly cookie mein (API set karti hai).
- `api/client.ts` token jodta hai; `401` par ek baar refresh karke request dobara bhejta hai.
- `RequireAuth` pages ko protect karta hai. Asli suraksha backend ki permissions hain.

---

## 🚀 Aage (planned)

- Role permissions aur history ki screens
- Calendar & Meetings (with Meet links)
- Notifications, reports
- Automated tests
- Azure SQL Database deployment (Free Tier), nginx

Kya ban chuka hai, ye [features-list.md](features-list.md) mein hai.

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
2. Update the connection string in `appsettings.json`
3. Set the secrets and create the database (see `backend-guide.md`, section 6)
4. Run `WorkERP.API` with the `https` profile
5. In `Portal_FE`: `npm install`, then `npm run dev`

---

**Maintained by:** Deepak Kumar Chaubey  
**Repository:** https://github.com/Chaubeydeepak/ERP-Portal
