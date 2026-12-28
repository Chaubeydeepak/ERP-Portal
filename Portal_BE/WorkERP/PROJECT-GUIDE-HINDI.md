# WorkERP: Project Guide (Hindi + English)

Ye file un logon ke liye hai jo project ko pehli baar samajhna chahte hain, chahe wo fresher hi kyu na ho.

## Is file mein kya hai

1. Ye project kya hai
2. Features
3. Tech stack
4. 5 projects: kyu banaye aur kaise jude hain
5. Ek request andar kaise chalti hai
6. Services: kaun kya karta hai
7. Zaroori words ka matlab
8. Database tables
9. Project apne computer par chalana
10. Step by step use karna
11. Common errors
12. Aage kya add ho sakta hai
13. 1 minute mein project explain karna

---

## 1. Ye project kya hai?

**WorkERP** ek **Personal ERP + Work Management System** hai. Simple shabdon mein: office ka kaam manage karne wala software.

- Kaun sa **project** chal raha hai
- Usme kaun se **tasks** hain
- Kaun sa task **kisko** diya gaya hai
- Kab tak karna hai aur abhi kahan tak pahuncha
- Kisne kya **badla**

**ERP** (Enterprise Resource Planning) ka matlab hai aisa system jisme company ke alag-alag kaam ek jagah manage hote hain.

**Abhi sirf backend bana hai.** Backend matlab wo hissa jo data save karta hai aur rules check karta hai. Screen (frontend) React mein baad mein banega. Tab tak hum **Swagger** (browser mein chalne wala testing page) se use karte hain.

---

## 2. Features (jo abhi bane hue hain)

| Area | Features |
|---|---|
| Login | Email + password login, logout, password change |
| Security | 5 galat password par account 15 minute lock, request limit, password hash |
| Users | Admin user banata hai, update, activate/deactivate, delete, password reset |
| Roles | Admin, Manager, Employee; har role ka access permissions se |
| Projects | Banana, dekhna, badalna, delete |
| Tasks | Status, priority, type, due date, assignee, `WERP-1` jaisa number |
| Search | Title ya number se search, filters, sorting, pages |
| My Tasks | Aaj ke, overdue, aane wale, bina date wale, aur unki ginti |
| History | Kisne banaya, kisne badla, purani aur nayi value |
| Email | Naya account, password reset aur role change par mail |

### Teen roles

| Role | Kya kar sakta hai |
|---|---|
| **Admin** | Sab kuch |
| **Manager** | Sirf apne projects (jisme member hai) aur unke saare tasks; task sirf Employee ko ya khud ko dena; project banana aur usme Employees jodna. Users banana ya role badalna nahi |
| **Employee** | Sirf apne tasks dekhna, banana, update karna; apne projects dekhna |

**Project members:** Manager aur Employee ko project tabhi dikhta hai jab wo uska member ho. Admin **Projects → Edit → Members** se jodta hai. Project ka task sirf member (ya Admin) ko assign ho sakta hai.

---

## 3. Tech stack

| Technology | Kya hai | Humne kyu use kiya |
|---|---|---|
| **C# / .NET 8** | Programming language aur platform | Fast, mazboot, long-term support wala |
| **ASP.NET Core Web API** | API banane ka framework | Frontend ya mobile app isse data le sakte hain |
| **Entity Framework Core 8** | ORM: C# code se database ka kaam | SQL haath se kam likhna padta hai |
| **SQL Server (Express)** | Database | Data yahan save hota hai; baad mein Azure SQL par ja sakta hai |
| **JWT** | Login token | Har request par password bhejne ki zarurat nahi |
| **BCrypt** | Password hashing | Asli password database mein save nahi hota |
| **FluentValidation** | Input check karna | Galat data andar aane se pehle rukta hai |
| **MailKit** | Email bhejna | Account aur role ke mails |
| **Swagger** | API testing page | Bina frontend ke sab test ho jata hai |
| **Git + GitHub** | Version control | Code ka history aur backup |

**Architecture:** Clean Architecture.

---

## 4. 5 projects: kyu banaye aur kaise jude hain

### Kyu banaye?

Sab code ek hi project mein likhte, to kuch time baad sab aapas mein mil jata. Ek cheez badalne par dusri toot jati.

Isliye har project ko **ek hi zimmedari** di. Ise restaurant ki tarah samjho:

| Project | Restaurant mein | Zimmedari |
|---|---|---|
| `WorkERP.API` | Waiter | Request lena aur jawab dena |
| `WorkERP.Application` | Chef | Business rules: kya karna hai, kaun kar sakta hai |
| `WorkERP.Domain` | Ingredients | Asli cheezein: User, Task, Project |
| `WorkERP.Infrastructure` | Fridge, gas, supplier | Database, token, email jaisi technical cheezein |
| `WorkERP.Shared` | Common bartan | Jo sab use karte hain |

### Har project ke andar kya hai

**`WorkERP.Domain`**
- `Entities/`: `User`, `Role`, `Permission`, `Project`, `TaskItem`, `AuditLog`, `EmailMessage` waghera
- `Enums/`: task ka status, priority, type
- Kisi dusre project par depend nahi karta

**`WorkERP.Application`**
- `Features/`: har feature ka alag folder (Auth, Users, Roles, Projects, Tasks, AuditLogs)
- `Interfaces/`: "mujhe ye kaam chahiye" wali list, jaise `IApplicationDbContext`
- `Common/`: paging aur current user ki details

**`WorkERP.Infrastructure`**
- `Data/`: database connection, migrations, starting data, history
- `Identity/`: password hash aur JWT token
- `Email/`: mail banana aur bhejna

**`WorkERP.API`**
- `Controllers/`: URLs (endpoints)
- `Authorization/`: permission check
- `Program.cs`: app yahan se start hoti hai
- `appsettings.json`: settings

**`WorkERP.Shared`**
- `Constants/`: role aur permission ke naam
- `Results/`: success/error aur paging
- `Helpers/`: aaj ki date nikalna

### Kaise jude hain (reference)

**Reference** ka matlab: ek project dusre project ki classes use kar sakta hai.

```
API            -> Application, Infrastructure, Shared
Infrastructure -> Application, Domain, Shared
Application    -> Domain, Shared
Domain         -> (kisi ko nahi)
Shared         -> (kisi ko nahi)
```

### Sabse important baat

`Application` ko database chahiye, par wo `Infrastructure` ko reference **nahi** karta. To kaise?

1. `Application` ek **interface** likhta hai: "mujhe users aur tasks save karne wala koi chahiye" (`IApplicationDbContext`)
2. `Infrastructure` wo kaam karke deta hai (`ApplicationDbContext`)
3. App start hote waqt dono ko jod diya jata hai (**Dependency Injection**)

**Faayda:** kal database ya email service badalni ho to sirf `Infrastructure` badlega, business rules wahi rahenge.

---

## 5. Ek request andar kaise chalti hai

Example: Manager ne naya task banaya.

```
1. Swagger se request:        POST /api/tasks
2. API, security:             token sahi hai? "Tasks.Create" permission hai?
3. API, TasksController:      input check karo (title khali to nahi?)
4. Application, TaskService:  project aur assignee hai? assign karne ki permission hai?
5. Domain, TaskItem:          naya task object bana
6. Infrastructure, DbContext: database mein save + history likhi
7. Response:                  201 Created, task number ke saath
```

Kisi bhi step par gadbad ho to wahin se error wapas jata hai.

---

## 6. Services: kaun kya karta hai

**Service** matlab wo class jisme ek feature ka asli logic hota hai. Controller sirf service ko bulata hai.

| Service | Kaam |
|---|---|
| `AuthService` | Login, logout, naya token, password change, account lock |
| `UserService` | User banana, update, role dena, password reset, delete |
| `RoleService` | Roles aur unki permissions dekhna aur badalna |
| `ProjectService` | Project banana, dekhna, badalna, delete |
| `TaskService` | Tasks, visibility rule, assign, My Tasks |
| `AuditLogService` | History padhna |
| `TokenService` | JWT aur refresh token banana |
| `PasswordHasher` | Password ko hash karna aur match karna |
| `AccountEmails` | Mail likh kar outbox table mein rakhna |
| `EmailSenderService` | Background mein har 10 second waiting mails bhejna |

---

## 7. Zaroori words ka matlab

| Word | Simple matlab |
|---|---|
| **API / Endpoint** | Ek URL jis par request bhejkar kaam karwate hain |
| **Entity** | C# class jo database ki table banti hai |
| **DTO** (`Request` / `Response`) | Data ka wo shape jo andar aata ya bahar jata hai |
| **Dependency Injection** | Class ko jo chahiye wo khud nahi banati; ASP.NET banakar deta hai |
| **Access token (JWT)** | Login ke baad milne wala pass, 15 minute valid |
| **Refresh token** | Bina password ke naya pass lene ke liye, 7 din valid. Browser mein `HttpOnly` cookie mein rehta hai, jise JavaScript padh nahi sakti |
| **Hash** | Password ko aise code mein badalna jise wapas password nahi bana sakte |
| **Permission** | Ek chhota haq, jaise `Tasks.Create` |
| **Migration** | Database mein badlav ka code |
| **Soft delete** | Data mitta nahi, sirf `IsDeleted = true` ho jata hai |
| **Outbox** | Bhejne wale mails ki waiting list |

---

## 8. Database tables

```
Users --< UserRoles >-- Roles --< RolePermissions >-- Permissions
Users --< RefreshTokens
Projects --< Tasks >-- Users (banane wala aur assignee)
Projects --< ProjectMembers >-- Users
AuditLogs        (history)
EmailMessages    (mail outbox)
```

`--<` ka matlab "ek ke bahut saare". Jaise ek project mein bahut saare tasks.

Har user, project aur task ke do ID hain: ek lamba **GUID** (database ke andar) aur ek chhota **Number** (URL mein). Projects 101 se shuru hote hain.

---

## 9. Project apne computer par chalana

### Zarurat
- .NET 8 SDK
- SQL Server Express
- Git
- Visual Studio 2022 ya VS Code

### Steps

**Step 1: Code lao**
```
git clone https://github.com/Chaubeydeepak/ERP-Portal.git
cd ERP-Portal/Portal_BE/WorkERP
```

**Step 2: Database ka address check karo**

`WorkERP.API/appsettings.json` mein `Server=.\\SQLEXPRESS` ko apne SQL Server ke hisab se badlo.

**Step 3: Secrets set karo** (ye GitHub par nahi jate)
```
dotnet user-secrets set "Jwt:Key" "koi-bhi-lambi-random-string-kam-se-kam-32-akshar" --project WorkERP.API
dotnet user-secrets set "Seed:AdminPassword" "aapka-admin-password" --project WorkERP.API
dotnet user-secrets set "Email:Password" "gmail-app-password" --project WorkERP.API
```

`Email:Password` mail bhejne ke liye hai. Iske bina baaki sab chalta hai. App password banane ke steps `backend-guide.md` ke section 15 mein hain.

**Step 4: Database banao**
```
dotnet tool restore
dotnet ef database update -p WorkERP.Infrastructure -s WorkERP.API
```

**Step 5: API chalao**
```
dotnet run --project WorkERP.API --launch-profile http
```

**Step 6:** Browser mein `http://localhost:5083/swagger` kholo.

---

## 10. Step by step use karna

> Ye saare kaam ab app ki screens se bhi ho sakte hain (http://localhost:5173): **Users**, **Projects**, **Tasks** aur **Dashboard**. Role permissions aur History ki screen abhi nahi hai, unke liye Swagger use karein.

Poori kahani: Admin login karta hai, do log add karta hai, project banata hai, phir task diya jata hai.

### Step 1: Admin login

`POST /api/auth/login`
```json
{ "email": "admin@workerp.local", "password": "aapka-admin-password" }
```

Response mein `accessToken` milega. Use copy karo, upar **Authorize** button dabao aur paste karo.

> Token 15 minute mein expire hota hai. `401` aane lage to dobara login karo.

### Step 2: Manager banao

`POST /api/users`
```json
{
  "fullName": "Ravi Kumar",
  "email": "ravi@example.com",
  "temporaryPassword": "Temp-Pass-123",
  "roles": ["Manager"]
}
```

- `email` hi uska **Login ID** hai, isliye asli email do
- Is email par Login ID, temporary password aur login URL ka mail jata hai
- Response mein uska `number` aata hai (jaise `2`)

### Step 3: Employee banao

Wahi API, bas role alag:
```json
{
  "fullName": "Neha Singh",
  "email": "neha@example.com",
  "temporaryPassword": "Temp-Pass-123",
  "roles": ["Employee"]
}
```

Maan lo Neha ka number `3` aaya.

### Step 4: Naya user pehli baar login

1. `POST /api/auth/login` temporary password se
2. Us token se **Authorize** karo
3. `POST /api/auth/change-password`
```json
{ "currentPassword": "Temp-Pass-123", "newPassword": "Mera-Apna-Pass-1" }
```
4. Response mein **naya** token milega, ab usse Authorize karo

> Password badalne se pehle user koi aur kaam nahi kar sakta.

### Step 5: Role badalna (Admin)

`PUT /api/users/3/roles`
```json
{ "roles": ["Manager"] }
```

Neha ko mail jayega, aur use dobara login karna hoga.

### Step 6: Kisi role ka access badhana ya ghatana (Admin)

1. `GET /api/roles` se role ka `id` lo
2. `GET /api/roles/permissions` se saari permissions dekho
3. `PUT /api/roles/{id}/permissions`
```json
{ "permissions": ["Tasks.View", "Tasks.Create", "Tasks.Update", "Projects.View"] }
```

> Ye **poori list replace** karta hai. Jo permission list mein nahi likhi, wo hat jayegi. Admin role badla nahi ja sakta.

### Step 7: Project banao (Admin ya Manager)

`POST /api/projects`
```json
{ "name": "HRMS", "description": "HR management system" }
```

Response mein `number` aayega, jaise `101`.

### Step 8: Task banao aur assign karo

`POST /api/tasks`
```json
{
  "title": "Login screen banana",
  "description": "Email aur password wali screen",
  "priority": "High",
  "type": "Feature",
  "dueDate": "2027-01-05",
  "projectNumber": 101,
  "assigneeNumber": 3
}
```

- `assigneeNumber` = jisko task dena hai
- Naya task hamesha `Todo` status se shuru hota hai
- Employee task banaye to wo apne aap usi ko assign hota hai

### Step 9: Task update karo

`PUT /api/tasks/1`
```json
{
  "title": "Login screen banana",
  "description": "Email aur password wali screen",
  "status": "InProgress",
  "priority": "High",
  "type": "Feature",
  "dueDate": "2027-01-05",
  "projectNumber": 101,
  "assigneeNumber": 3
}
```

> `PUT` mein **saari fields** bhejni hoti hain. Jo chhodi wo khali ho jayegi.

| Field | Values |
|---|---|
| `status` | `Todo`, `InProgress`, `Blocked`, `Done`, `Cancelled` |
| `priority` | `Low`, `Medium`, `High`, `Critical` |
| `type` | `General`, `Bug`, `Feature`, `Improvement`, `Research` |

### Step 10: Kaam dekho

| Kya dekhna hai | API |
|---|---|
| Mere saare khule tasks | `GET /api/tasks/my` |
| Aaj ke tasks | `GET /api/tasks/my?view=Today` |
| Late tasks | `GET /api/tasks/my?view=Overdue` |
| Ginti (dashboard ke liye) | `GET /api/tasks/my/summary` |
| Search | `GET /api/tasks?search=login` |
| Filter | `GET /api/tasks?status=InProgress&projectNumber=101` |

### Step 11: History dekho (Admin)

```
GET /api/audit-logs                  sab kuch
GET /api/audit-logs/tasks/1          ek task ki history
GET /api/audit-logs/projects/101     ek project ki history
```

---

## 11. Common errors

| Code | Matlab | Kya karein |
|---|---|---|
| `400` | Input galat hai | Response mein likha message padho |
| `401` | Login nahi hai ya token expire | Dobara login karke Authorize karo |
| `403` | Aapko permission nahi | Sahi role wale user se karo |
| `404` | Cheez nahi mili (ya aapko dikhti nahi) | Number check karo |
| `409` | Takraav, jaise email pehle se hai | Dusri value do |
| `429` | Bahut zyada login requests | 1 minute ruko |
| `500` | Server error | API ke log mein poora error dekho |

---

## 12. Aage kya add ho sakta hai

**Task ko behtar karna**
- Comments aur `@mention`
- Subtasks / checklist
- File attachments
- Tags
- Kanban board
- Recurring (baar-baar aane wale) tasks
- Time tracking

**Naye features**
- Meetings aur calendar (meet link ke saath)
- Reminders aur in-app notifications
- Dashboard aur reports
- React frontend aur mobile app

**ERP modules**
- Clients / CRM
- Attendance aur leave
- Expenses aur invoices

**Technical sudhaar**
- Automated tests
- Forgot password aur set-password link
- Azure par deploy, CI/CD (GitHub Actions)

---

## 13. 1 minute mein project explain karna

> "WorkERP ek work management system hai. Isme Admin users banata hai aur unhe Admin, Manager ya Employee role deta hai. Managers projects aur tasks banakar assign karte hain, aur employees apne tasks update karte hain. Har badlav ki history rehti hai aur account se jude mails jate hain.
>
> Backend ASP.NET Core 8 mein Clean Architecture se bana hai, jisme 5 projects hain: API, Application, Domain, Infrastructure aur Shared. Database SQL Server hai, Entity Framework Core ke saath. Security ke liye JWT, refresh token, permission-based access aur BCrypt use kiya hai."

---

## Aur detail chahiye?

| File | Kya milega |
|---|---|
| `backend-guide.md` | Code level ki poori explanation (English) |
| `architecture.md` | Project structure |
| `features-list.md` | Features ka status |
| `coding-rules.md` | Code likhne ke rules |
