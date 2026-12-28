# WorkERP Backend: Learning Module

Shuru se ab tak backend mein kya use hua, **kyu** hua, kahan likha hai, aur interview mein kaise bolna hai.

- Setup ke commands aur tables: [backend-guide.md](backend-guide.md)
- Project kya karta hai (simple bhasha): [PROJECT-GUIDE-HINDI.md](PROJECT-GUIDE-HINDI.md)
- Frontend ke notes: [../../Portal_FE/LEARNING-NOTES.md](../../Portal_FE/LEARNING-NOTES.md)

Padhne ka tareeka: ek section padho, uski file kholo, phir "Interview mein bolo" apne shabdon mein bolkar dekho.

## Index

| Part | Sections |
|---|---|
| Buniyad | 1 Tech stack, 2 Clean Architecture, 3 Program.cs, 4 Dependency Injection, 5 Configuration aur secrets |
| Data | 6 EF Core, 7 Entities aur relations, 8 Migrations, 9 LINQ, async, paging |
| Security | 10 Password, 11 JWT, 12 Refresh token aur cookie, 13 Authorization, 14 Baaki suraksha |
| Features | 15 Controller se database tak, 16 Validation aur errors, 17 Audit aur soft delete, 18 Email outbox |
| Interview | 19 Project introduce karna, 20 Sawal jawab, 21 Kamiyan jo pata honi chahiye |

---

## 0. Kis order mein bana

| Step | Kaam | Seekhne ka topic |
|---|---|---|
| 1 | 5 projects, entities | Clean Architecture |
| 2 | DbContext, connection string, migration | EF Core, DI |
| 3 | Roles, permissions, first admin | Seeding |
| 4 | Login, JWT, refresh token, lockout | Authentication |
| 5 | Permission policies, user aur role APIs | Authorization (RBAC) |
| 6 | Login by default, global error handling | Secure defaults |
| 7 | Projects aur tasks, visibility | Business rules |
| 8 | Chhote numbers, paging | Performance |
| 9 | Audit history | ChangeTracker, transaction |
| 10 | Filters, search, My Tasks | `IQueryable` |
| 11 | Email | Outbox, BackgroundService |
| 12 | Refresh token cookie mein | Browser security |

---

## 1. Tech stack: kya aur kyu

| Cheez | Kaam | Kyu chuna |
|---|---|---|
| **ASP.NET Core 8 Web API** | HTTP API | LTS version, fast, DI aur security andar se |
| **SQL Server Express** | Database | Free, relational data ke liye theek |
| **Entity Framework Core 8** | ORM: C# se database | SQL haath se kam, migrations, SQL injection se bachav |
| **JwtBearer** | Token check karna | Stateless API authentication |
| **BCrypt.Net-Next** | Password hash | Jaan boojhkar slow, salt andar |
| **FluentValidation** | Input rules | Rules alag class mein, controller saaf |
| **MailKit** | Email bhejna | .NET ki purani `SmtpClient` ki jagah recommended |
| **Data Protection** | Mail body encrypt | .NET ka built-in encryption |
| **Swashbuckle (Swagger)** | API ko browser se test | Documentation apne aap |

---

## 2. Clean Architecture: 5 projects

```
            API  ----------------.
             |                    \
             v                     v
       Infrastructure ------->  Application
             |                     |
             v                     v
           Domain  <---------------'        (Shared: sab use kar sakte hain)
```

| Project | Kya rehta hai | Kise jaanta hai |
|---|---|---|
| `Domain` | Entities, enums (`User`, `TaskItem`) | kisi ko nahi |
| `Shared` | Constants, `Result`, `AppClock` | kisi ko nahi |
| `Application` | Business rules: services, DTOs, validators, interfaces | Domain, Shared |
| `Infrastructure` | Bahari duniya: database, JWT, BCrypt, email | Application, Domain, Shared |
| `API` | Controllers, policies, `Program.cs` | Application, Infrastructure, Shared |

**Sabse important rule: Dependency Inversion.** `Application` ko database chahiye, par wo `Infrastructure` ko reference nahi karti. Wo sirf **interface** likhti hai (`IApplicationDbContext`, `ITokenService`), aur `Infrastructure` usse **implement** karti hai.

**Kyu:** business rules database ya email library par depend nahi karte; unhe badalna ya test mein nakli (fake) lagana aasaan hota hai.

Imaandari se: `Application` mein `Microsoft.EntityFrameworkCore` package hai (`DbSet`, `ToListAsync`). Ye ek aam, jaan boojhkar liya gaya **trade-off** hai: alag repository layer nahi banani padi.

**Interview mein bolo:** "Dependencies andar ki taraf point karti hain. Application interfaces define karti hai, Infrastructure implement karti hai. Isko Dependency Inversion kehte hain."

---

## 3. Program.cs: app kaise start hoti hai

Do hisse hain:

1. **`builder.Services...`**: services **register** karna (app ko batana ki kya-kya available hai).
2. **`app.Use...`**: **middleware pipeline** (har request kin kadmon se guzregi).

```
Request
  -> UseForwardedHeaders     proxy ke peeche asli IP
  -> UseExceptionHandler     neeche kahin bhi error ho, yahin pakdo
  -> Swagger (sirf Development)
  -> UseHttpsRedirection     http ko https par
  -> UseRateLimiter          bahut zyada request roko
  -> UseAuthentication       tum kaun ho?      (token padhna)
  -> UseAuthorization        ijazat hai?       (policy check)
  -> MapControllers          sahi action chalao
```

**Order matter karta hai.** Authentication pehle, warna authorization ko pata hi nahi user kaun hai. Exception handler upar, warna neeche ke errors nahi pakdega.

`app.Run()` se pehle `SeedAdminAsync()` pehla admin banata hai agar koi admin nahi hai.

**Interview mein bolo:** "Middleware ek pipeline hai; har middleware request ko aage bhej sakta hai ya wahin jawab de sakta hai."

---

## 4. Dependency Injection (DI)

Class apni zaroorat ki cheez khud `new` nahi karti; **constructor** mein maangti hai, aur ASP.NET ka container deta hai.

```csharp
public TaskService(IApplicationDbContext db, ICurrentUser currentUser, AppClock clock)
```

### Teen lifetimes (interview mein pakka poochte hain)

| Lifetime | Kab naya banta hai | Is project mein |
|---|---|---|
| **Singleton** | App mein ek hi baar | `PasswordHasher`, `TokenService`, `AppClock` |
| **Scoped** | Har HTTP request par ek | `ApplicationDbContext`, saari services |
| **Transient** | Har baar maangne par | abhi khud koi register nahi kiya |

- `DbContext` **scoped** hai kyunki wo ek request ke changes track karta hai aur thread-safe nahi hai.
- Singleton ke andar scoped service seedhe nahi le sakte (**captive dependency**). Isliye `EmailSenderService` (background, app-long) `IServiceScopeFactory` se apna scope banata hai.

Registration do jagah hai: `AddApplication()` aur `AddInfrastructure()`. Har layer apni cheezein khud register karti hai, isliye `Program.cs` chhota rehta hai. `this IServiceCollection` wale ye **extension methods** hain.

**Nayi service jodni ho:** interface banao, class banao, `AddApplication()` mein `AddScoped<IX, X>()`, controller ke constructor mein maango.

---

## 5. Configuration aur secrets

| Jagah | Kya | Git mein? |
|---|---|---|
| `appsettings.json` | Connection string, Jwt Issuer/Audience, email host | Haan |
| **user-secrets** | `Jwt:Key`, `Seed:AdminPassword`, `Email:Password` | **Nahi** |
| Environment variables | Server par; `Jwt__Key` (do underscore) | Nahi |

Baad wali jagah pehle wali ko override karti hai. User-secrets sirf `Development` mein load hote hain aur aapke Windows profile mein **bina encryption** ke rakhe jate hain; unka faayda sirf itna hai ki wo Git mein nahi jate.

**Options pattern:** `services.Configure<EmailSettings>(...)` se settings ek typed class ban jati hain, jo `IOptions<EmailSettings>` se milti hai.

**Fail fast:** `Jwt:Key` 32 bytes se chhoti ho to app start hi nahi hoti. Galti production mein baad mein pata chalne se achha hai turant pata chale.

---

## 6. EF Core aur DbContext

- **ORM:** C# class = table, object = row, property = column.
- **`DbContext`:** database se baat karne ka darwaza; ek **Unit of Work**.
- **`DbSet<User>`:** `Users` table.
- **Change Tracker:** load kiye objects ko yaad rakhta hai; `SaveChangesAsync()` par khud `INSERT` / `UPDATE` / `DELETE` banata hai.

```csharp
user.FailedLoginCount++;
await _db.SaveChangesAsync();   // EF khud UPDATE query banata hai
```

Ek `SaveChanges` apne aap ek **transaction** hota hai.

`OnModelCreating` (**Fluent API**) mein: column length, unique index, composite key, relations, delete behavior, query filters, seed data.

| Cheez | Matlab | Example |
|---|---|---|
| **Unique filtered index** | Sirf zinda rows mein unique | Email, `[IsDeleted] = 0` |
| **DeleteBehavior.Restrict** | Jude data wale parent ko hard delete nahi hone dena | Task -> Project |
| **Concurrency token** | Save ke waqt value badli mili to error | `RefreshToken.IsRevoked` |
| **Identity column** | Database khud agla number de | `User.Number`, projects 101 se |

---

## 7. Entities aur relations

`BaseEntity` (**abstract class**, inheritance): `Id`, `CreatedAt`, `UpdatedAt`, kisne banaya/badla/delete kiya, `IsDeleted`.

```
Users --< UserRoles >-- Roles --< RolePermissions >-- Permissions
Users --< RefreshTokens
Projects --< Tasks >-- Users (CreatedBy, Assignee)
AuditLogs, EmailMessages
```

- **Many-to-many:** database ek user ke kai roles rakh sakta hai, par hamara niyam (validator) **ek user, ek role** hai; ek role ke kai users hote hain; beech mein **join table** `UserRoles` jiski **composite key** (`UserId`, `RoleId`) hai.
- **Navigation property:** `user.UserRoles` jaisi property jisse jude data tak pahunchte hain.

### Guid Id aur int Number dono kyu?

| | `Id` (Guid) | `Number` (int) |
|---|---|---|
| Kahan | Andar, foreign keys | URL aur screen |
| Faayda | Code mein pehle hi ban jata hai, guess nahi hota | Chhota, padhne mein aasaan (`WERP-12`) |

Number guess ho sakta hai, isliye har request par **visibility check** zaroori hai (section 13).

---

## 8. Migrations

```powershell
dotnet ef migrations add AddSomething -p WorkERP.Infrastructure -s WorkERP.API
dotnet ef database update            -p WorkERP.Infrastructure -s WorkERP.API
```

- **Code First:** pehle C# class, usse table.
- `add` sirf badlav ka code banata hai; `update` database par lagata hai.
- `__EFMigrationsHistory` table yaad rakhti hai ki kaun si lag chuki.
- `-p` = migrations kis project mein, `-s` = settings kis startup project se.
- **Seeding (`HasData`):** roles aur permissions migration ke saath aate hain. Ids fixed rakhni padti hain, warna har migration mein badlav dikhega.
- Admin `HasData` se nahi, startup par `AdminSeeder` se banta hai, kyunki password secret hai.

---

## 9. LINQ, async aur paging

### IQueryable vs IEnumerable

`IQueryable` query ka **plan** hai; SQL tab chalti hai jab `ToListAsync`, `FirstOrDefaultAsync`, `CountAsync` bulao (**deferred execution**). Isliye filter jodte jao, database sirf zaroori rows deta hai.

```csharp
VisibleTo(actor).Filter(filter).Sort(...)   // abhi koi SQL nahi chali
   .ToPagedAsync(page)                      // ab chali: COUNT + ek page
```

- **Projection** (`Select` into DTO): sirf zaroori columns, aur password hash kabhi bahar nahi jata.
- **`Include` / `ThenInclude`:** jude data saath load karna; na karne par loop mein **N+1 problem** ho sakti hai.
- **Paging:** `Skip` + `Take`, page size par upar ki had.

### async / await

Database ka wait karte waqt thread **free** ho jata hai aur dusri request le sakta hai. Ek request tez nahi hoti, server zyada requests jhel pata hai (**scalability**). `CancellationToken`: client chala gaya to kaam rok do.

### DTO

Entity seedhe nahi bhejte; `record` DTOs (`CreateUserRequest`, `TaskResponse`) bhejte hain. Kyu: hash leak na ho, aur client wo field set na kar sake jo usko nahi karni chahiye (**over-posting**).

---

## 10. Password: hashing

- **Encryption** wapas khul sakti hai; **hashing** nahi. Password hash hota hai.
- **BCrypt:** har password ke saath alag random **salt** (same password, alag hash), aur jaan boojhkar **slow**, taaki crack karna mehenga ho.
- Login par: `Verify(diya gaya password, saved hash)`.
- BCrypt sirf pehle 72 bytes padhta hai, isliye max length 72 rakhi.

---

## 11. JWT: poora samjho

### Kyu

HTTP **stateless** hai: server pichli request yaad nahi rakhta. Login ke baad server ek **signed token** deta hai; client har request mein bhejta hai:

```
Authorization: Bearer <token>
```

Server sirf signature check karta hai, database mein session nahi dhoondta.

### Token ke 3 hisse

```
header . payload . signature
```

| Hissa | Kya |
|---|---|
| Header | Algorithm: `HS256` |
| Payload | **Claims** (user ki jaankari) |
| Signature | header + payload ko secret key se sign kiya hua |

> Header aur payload sirf **Base64Url encoded** hain, encrypted **nahi**. Koi bhi padh sakta hai. Password ya secret kabhi mat daalo.

### Claims (`TokenService.cs`)

| Claim | Matlab |
|---|---|
| `sub` | subject: user ki Id |
| `email`, `name` | kaun |
| `jti` | is token ki unique id |
| `role` (kai ho sakte) | Admin / Manager / Employee |
| `permission` (kai) | jaise `Tasks.Create` |
| `must_change_password` | temporary password wala |
| `iss`, `aud`, `exp` | neeche dekho |

### Issuer, Audience, Key

| Setting | Value | Sawal jiska jawab deta hai |
|---|---|---|
| **Issuer** (`iss`) | `WorkERP.API` | Token **kisne banaya**? |
| **Audience** (`aud`) | `WorkERP.Client` | Token **kiske liye** hai? |
| **Key** | user-secrets mein | Signature asli hai? |
| **Lifetime** (`exp`) | 15 minute | Abhi valid hai? |

**Issuer/Audience kyu:** maan lo ek company ke do apps galti se same key use karein. App A ka token App B par bhi signature check pass kar lega. Issuer aur audience check use reject kar dete hain.

Ye dono secret **nahi** hain, sirf naam hain. Secret sirf **Key** hai: jiske paas key hai wo kisi bhi role ka token bana sakta hai.

### Validation settings (`DependencyInjection.cs`, Infrastructure)

| Setting | Kyu |
|---|---|
| `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, `ValidateIssuerSigningKey` | chaaron check on |
| `ValidAlgorithms = HS256` | token khud algorithm na chun sake (`alg: none` jaisi chaal) |
| `ClockSkew = 30s` | ghadiyon ka thoda farak; default 5 minute hota hai |
| `MapInboundClaims = false` | claim names waise hi rahein (`sub` lamba URL na bane) |
| `NameClaimType`, `RoleClaimType` | `User.Identity.Name` aur `IsInRole` sahi claim padhein |

### HS256 vs RS256

| | HS256 (humne use kiya) | RS256 |
|---|---|---|
| Key | Ek hi: sign aur verify | Private sign, public verify |
| Kab | Ek hi API banati aur check karti hai | Kai services ya bahari identity provider |

### JWT ki kami

Ek baar diya token **expiry tak** valid rehta hai; server use wapas nahi le sakta. Isliye life chhoti (15 min) aur saath mein refresh token.

**Interview mein bolo:** "JWT signed hota hai, encrypted nahi. Main issuer, audience, signature, algorithm aur expiry validate karta hoon. Access token chhota rakha hai kyunki use revoke nahi kar sakte."

---

## 12. Refresh token aur cookie

| | Access token | Refresh token |
|---|---|---|
| Kya hai | JWT | 64 random bytes (JWT nahi) |
| Life | 15 minute | 7 din |
| Server par save | Nahi | Haan, sirf **SHA-256 hash** |
| Browser mein | Memory | **HttpOnly cookie** |
| Revoke | Nahi | Haan |

**Password ke liye BCrypt, token ke liye SHA-256 kyu?** Password chhota aur guess ho sakta hai, isliye slow hash. Token lamba random hai, guess nahi hota; aur har refresh par usse dhoondhna hai, to fast aur har baar same hash chahiye.

### Rotation aur reuse detection (`AuthService.RefreshAsync`)

```
refresh aaya -> hash se dhoondho
  nahi mila            -> 401
  pehle se revoked     -> koi copy use kar raha hai: user ke SAARE session band -> 401
  expired / inactive   -> 401
  sahi                 -> purana revoke, naya jodi do
```

Do request ek hi token se ek saath aayein to **concurrency token** sirf ek ko pass hone deta hai.

### Cookie flags (`RefreshTokenCookie.cs`)

| Flag | Kis se bachata hai |
|---|---|
| `HttpOnly` | XSS: script cookie padh nahi sakti |
| `Secure` | Network par bina HTTPS nahi jati |
| `SameSite=Strict` | CSRF: dusri site se shuru request ke saath nahi jati |

**CORS kyu nahi lagaya:** browser ko frontend aur API ek hi address lagte hain (`/gw` proxy). Alag domain par deploy karoge tab CORS aur cookie settings par dobara sochna hoga.

---

## 13. Authorization

**Authentication** = tum kaun ho (401). **Authorization** = kya kar sakte ho (403).

### RBAC + permissions

User -> Roles -> Permissions. Code **permission** check karta hai, role ka naam nahi:

```csharp
[Authorize(Policy = PermissionNames.UsersCreate)]
```

Isliye Manager ko naya haq dena ho to database ki entry badalti hai, code nahi. `Admin` ko sab allowed hai.

### Policies (`Authorization` folder)

| Cheez | Kaam |
|---|---|
| **DefaultPolicy** | sirf `[Authorize]` likha ho tab |
| **FallbackPolicy** | kuch na likha ho tab bhi login zaroori (**secure by default**) |
| `AllowTemporaryPassword` | temporary password wala sirf change-password aur `me` |
| Har permission ki policy | `PermissionNames` se **reflection** se banti hai |
| `[AllowAnonymous]` | login, refresh, logout |

### Do level ke check

1. **Endpoint:** kya ye user tasks dekh sakta hai? (policy)
2. **Data:** kaun se rows? (`ProjectAccess.VisibleProjects`, `TaskService.VisibleTo`): Admin sab; Manager (`Tasks.ViewAll`) apne member projects ke saare tasks; baaki sirf apne banaye ya assigned.

Pehli check **role/permission based** hai, doosri **resource based** (is data se user ka rishta kya hai, jaise project membership).

Sirf pehla check ho to koi URL mein number badalkar dusre ka task padh lega (**IDOR**, Insecure Direct Object Reference). Na dikhne wale task par `404` dete hain, taaki pata bhi na chale ki wo hai.

User id hamesha **token** se lete hain, request body se nahi.

---

## 14. Baaki suraksha

| Cheez | Kya |
|---|---|
| **Lockout** | 5 galat password = 15 minute |
| **Rate limiting** | per IP per minute: login 10, refresh 60 (**fixed window**) |
| **Ek jaisa jawab** | bache attempts aur lock anjaan email par bhi waise hi dikhte hain (`UnknownLoginTracker`, nakli hash verify), to email maujood hai ya nahi pata nahi chalta |
| **Forced password change** | temporary password wale token mein koi role/permission nahi |
| **Session revoke** | password badalne, reset, deactivate, delete, role badalne par refresh tokens band |
| **Admin rules** | Admin ko sirf Admin sambhale; aakhri Admin hat nahi sakta; khud ko delete nahi |
| **SQL injection** | LINQ se bani query **parameterised** hoti hai |

Role ki **permissions** badalne par session band nahi hota; naya access agle refresh par (15 minute ke andar) lagta hai.

---

## 15. Ek request: controller se database tak

`POST /api/tasks`

```
Middleware        -> rate limit, token check
[Authorize]       -> Tasks.Create policy
TasksController   -> ValidateAsync(request)         galat to 400
                  -> CurrentActor                   token se id, permissions
ITaskService      -> business rules                 assign ki ijazat? project hai?
IApplicationDbContext -> Add + SaveChangesAsync     audit line bhi saath
                  <- Result<TaskResponse>
Controller        -> 201, ya ToProblem(error)
```

**Controller patla**, niyam service mein. Kyu: controller sirf HTTP samajhta hai; service ko bina HTTP ke test kiya ja sakta hai.

`ApiControllerBase` mein saajha code hai (inheritance).

---

## 16. Validation aur errors

- **FluentValidation:** `AbstractValidator<T>` mein rules; `AddValidatorsFromAssembly` sab ko ek saath register karta hai. Validator ko code mein khud bulate hain.
- **Do tarah ki galti:** input ka format (validator) aur business rule (service).
- **Result pattern:** "task nahi mila" jaisi expected galti ke liye exception nahi, `Result` / `Error` lautate hain. `ErrorType` se status code banta hai.
- **Unexpected error:** `UseExceptionHandler` + `AddProblemDetails`: log mein detail, client ko sirf saaf JSON.

| Code | Kab |
|---|---|
| 200 / 201 / 204 | safal / naya bana / kuch lautana nahi |
| 400 | input galat |
| 401 | login nahi ya token expire |
| 403 | ijazat nahi |
| 404 | nahi mila |
| 409 | takraav (email pehle se hai) |
| 429 | bahut zyada requests |

**ProblemDetails** errors ka standard format hai, isliye frontend ek hi function se sab padh leta hai.

---

## 17. Soft delete aur audit

**Soft delete:** row mitate nahi, `IsDeleted = true`. **Global query filter** har query mein `IsDeleted = 0` apne aap jodta hai. Kyu: history bachti hai, galti sudhar sakti hai.

**Audit:** `ApplicationDbContext.SaveChanges` ko **override** kiya hai.

```
ChangeTracker se dekho kya badla
  -> who columns bharo
  -> transaction: data save, phir history save   (dono ya koi nahi)
```

Kisi service ko history likhne ka code nahi likhna padta. Password kabhi log nahi hota, sirf "changed". History dekhne ka haq `Audit.View` (sirf Admin).

---

## 18. Email: Outbox pattern

**Dikkat:** request ke andar mail bhejo to API slow, aur Gmail band ho to user banana fail.

**Hal:**

```
Request:     user save + mail EmailMessages table mein   (ek hi SaveChanges)
Background:  har 10 second waiting mails -> SMTP se bhejo
             fail -> thodi der baad dobara, max 5 baar
```

- `BackgroundService`: app ke saath chalne wala kaam.
- Body mein temporary password hota hai, isliye **Data Protection** se encrypt, aur bhejne ke baad mita dete hain.
- Gmail ke liye normal password nahi, **App Password** chahiye: `dotnet user-secrets set "Email:Password" "..." --project WorkERP.API`

Mail **kam se kam ek baar** jati hai: bhejne ke turant baad, save se pehle app band ho to dobara ja sakti hai.

---

## 19. Project interview mein kaise introduce karein

> "WorkERP ek work management system hai. Backend ASP.NET Core 8 mein Clean Architecture se banaya hai, SQL Server aur EF Core ke saath. JWT access token aur rotating refresh token se authentication hai, permission-based authorization hai, audit history hai, aur email outbox pattern se jati hai. Frontend React aur TypeScript mein bana raha hoon."

Sirf wahi bolo jo aap samjha sakte ho. Jo abhi bana nahi (deployment, tests) use bana hua mat batao.

---

## 20. Interview sawal jawab

**Q. Authentication aur authorization?**
Pehchaan vs ijazat. 401 vs 403.

**Q. `AddScoped`, `AddSingleton`, `AddTransient`?**
Per request, poori app mein ek, har baar naya.

**Q. Middleware aur filter mein farak?**
Middleware har request par pipeline mein chalta hai; filter MVC ke andar, controller/action ke aas-paas.

**Q. JWT chori ho jaye to?**
Expiry tak chalega. Isliye chhoti life, HTTPS, memory mein rakhna; refresh token revoke kar sakte hain.

**Q. Logout ke baad access token?**
Technically expiry (15 min) tak valid. Turant band karna ho to deny-list ya har request par database check chahiye, jo stateless ka faayda kam karta hai.

**Q. Repository pattern kyu nahi?**
EF Core ka `DbContext` pehle se Unit of Work aur `DbSet` repository jaisa hai; ek aur layer se abhi faayda nahi tha. Interface `IApplicationDbContext` se dependency ulti rakhi.

**Q. MediatR / CQRS kyu nahi?**
Project chhota hai; simple service classes kaafi hain.

**Q. `FirstOrDefault` vs `SingleOrDefault`?**
Pehla pehli match leta hai; dusra ek se zyada match par error deta hai.

**Q. `record` vs `class`?**
`record` value se compare hota hai aur DTO ke liye chhota likha jata hai.

**Q. Extension method?**
`this` parameter wala static method, jaise `AddInfrastructure`.

---

## 21. Kamiyan jo pata honi chahiye

Interview mein "isme aur kya sudhaaroge?" ka imaandar jawab. Ye abhi **code mein theek nahi** hain:

| Kami | Sudhaar |
|---|---|
| Koi automated test nahi | xUnit se services aur integration tests |
| Anjaan email ki ginti memory mein hai: restart par mit jati hai aur kai servers mein saajhi nahi | Redis jaisa shared cache |
| Purane refresh tokens table mein jama hote rehte hain | Background job se safai |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` package juda hai par use nahi hota | Hata do |
| Logging sirf console par | Serilog, file ya monitoring |
| Deployment aur health check nahi | Azure, `/health` endpoint |
| Encryption keys ek hi computer par | Server par shared key storage |
