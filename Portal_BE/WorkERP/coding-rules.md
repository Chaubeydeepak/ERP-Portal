# WorkERP Coding Rules

## Layers
- `Domain` references no other project. `Shared` references no other project.
- `Application` references only `Domain` and `Shared`. It never uses `Infrastructure`.
- When `Application` needs something technical, declare an interface in `Application/Interfaces` and implement it in `Infrastructure`.
- Each layer registers its own classes in its `DependencyInjection.cs`.

## Folders
- One folder per feature: `Application/Features/<Feature>/` holds its models, validators, service interface and service.
- One controller per feature in `API/Controllers`.

## Naming
- Classes, methods and properties: `PascalCase`. Parameters and local variables: `camelCase`. Private fields: `_camelCase`.
- Interfaces start with `I`. Async methods end with `Async`.
- Input models end with `Request`, output models end with `Response`.
- Do not use names that .NET already has, such as `Task` or `TaskStatus`. Use `TaskItem` and `WorkTaskStatus`.

## Controllers
- No business logic. Validate, call the service, return the result.
- Inherit from `ApiControllerBase`.
- Protect every action with `[Authorize(Policy = PermissionNames.X)]`. Without it, any logged-in user can call the action.
- Use `[AllowAnonymous]` only when an action must work without login, such as `login`.
- Do not catch unexpected errors in controllers; the global exception handler returns the `500` response and logs the error.
- Take the current user's id from the token, never from the request body.

## Services
- Return a `Result` for expected failures (not found, conflict, forbidden). Do not throw exceptions for them.
- When a user may only see some rows, put that rule in one method (see `TaskService.VisibleTo` and `ProjectAccess.VisibleProjects`) and use it for read, update and delete.
- Never return an entity from the API. Map it to a `Response`.
- Pass the `CancellationToken` to database calls.
- URLs, requests and responses use `Number`, not the GUID `Id`.
- List endpoints are paged with `ToPagedAsync`.
- For reading, use `Select` to take only the needed columns.
- Get "today" from `AppClock`, not from `DateTime.Now`.
- Put list filters and sorting in a `<Feature>Queries` class.
- Every sorted, paged list ends with a unique sort key such as `Number`.

## Validation
- Every request with input has a FluentValidation validator.

## Database
- New entities inherit from `BaseEntity` (link tables do not).
- Set max lengths and indexes in `ApplicationDbContext`.
- Delete by setting `IsDeleted = true`, and add a query filter for the entity.
- Change the schema only through migrations. Do not edit an applied migration.
- History is written by `ApplicationDbContext`; services do not write it. Save through `SaveChangesAsync`, because `ExecuteUpdate` and raw SQL skip it.
- A new main entity must be added to `AuditTrail` so its changes are logged.

## Query parameters
- Never give a `[FromQuery]` object the same name as one of its query keys (`page`): binding then fails silently. Use `paging`.
- Test paging with page 2, not only page 1.

## Security
- Never commit passwords or keys. Use `dotnet user-secrets` locally.
- Send mail only through the outbox (`IAccountEmails`), never directly inside a request. Do not log mail bodies.
- Store passwords as BCrypt hashes and refresh tokens as hashes.
- Role and permission names come from `Shared/Constants`, never typed as text.

## Git
- Build before committing. One commit per feature or fix, with a message that says what changed.

## Documents
- Update `features-list.md`, `coding-rules.md`, `architecture.md`, `README.md` (also the root and `Portal_FE` ones) and `backend-guide.md` together with the code.

## Frontend (`Portal_FE`)
- One component per file. Component files and names use `PascalCase`.
- A component used by one feature goes in `features/<feature>/components`; used by two or more, in `components`.
- Pages go in `features/<feature>/pages`.
- Components do not call the API directly; they use the feature's `api.ts`.
- All requests go through `api/client.ts` and use the `/gw` names from `gateway.ts`.
- Split a file when it grows beyond about 150 lines.
- Do not create empty folders in advance.
- Keep the access token in memory only. Never put a token in `localStorage` or `sessionStorage`.
- Refresh tokens only through `refreshSession()` in `api/session.ts`: two refresh calls at once end every session.
- Change data with `useMutation` and then invalidate the related query key.
- Filters and page numbers belong in the URL; debounce text search.
- Use `components/ConfirmDelete.tsx` before deleting.
- Side panels use `components/Drawer.tsx`; buttons use `components/Button.tsx` (set `type="submit"` in forms).
- Check forms with a zod schema (`schemas.ts`) matching the backend validator.
- Hiding a page or button is for comfort; the backend must always check the permission.
- Values starting with `VITE_` are visible in the browser: never put secrets in them.
