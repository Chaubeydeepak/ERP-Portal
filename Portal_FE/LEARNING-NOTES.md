# Frontend Learning Notes (Hindi + English)

Har step ke saath ye file badhegi. Har topic mein:

- **Kya hai:** simple matlab
- **Project mein:** kaunsi file mein use hua
- **Interview mein bolo:** technical words ke saath ek ready jawab

---

## 0. Project ko interview mein kaise introduce karein

> "Maine WorkERP naam ka work management portal banaya hai. Frontend React 19 aur TypeScript mein hai, build tool Vite hai. Code feature-based structure mein organised hai. Client-side routing React Router se, server state TanStack Query se aur HTTP calls ek centralised Axios instance se hoti hain. Frontend backend ko ek gateway path (`/gw`) se call karta hai, jise development mein Vite proxy rewrite karta hai. Backend ASP.NET Core 8 Web API hai."

> Abhi **step 1** bana hai (setup, layout, routing, proxy). Login aur tasks ki screens aage aayengi; interview mein wahi bolo jo ban chuka ho.

---

## 1. App start kaise hoti hai

```
index.html  ->  src/main.tsx  ->  StrictMode
                                    -> Providers      (TanStack Query)
                                        -> AppRouter  (URL ke hisab se page)
                                            -> AppLayout (sidebar)
                                                -> DashboardPage
                                                    -> BackendStatus
                                                        -> Card
```

Is tree ko **component tree** kehte hain.

---

## 2. React

**Kya hai:** UI banane ki JavaScript library. UI ko chhote reusable tukdon (**components**) mein todte hain.

**Core ideas:**

| Term | Matlab |
|---|---|
| **Declarative** | Aap batate ho UI **kaisa dikhna** chahiye; DOM React badalta hai |
| **SPA** | Ek HTML page load hota hai; aage ke page JavaScript badalti hai |
| **Virtual DOM** | Memory mein UI ka halka nakshaa (objects ka tree) |
| **Reconciliation** | Naye aur purane tree ko compare karna (**diffing**) |
| **One-way data flow** | Data parent se child ki taraf jata hai |

**Render kaise hota hai:**
```
state / props badle
  -> Render phase:  component function dobara chalta hai, naya tree banta hai
  -> Diffing:       purane tree se compare
  -> Commit phase:  sirf farak wala hissa real DOM mein
```

**Interview mein bolo:** "React declarative, component-based library hai. State change par component re-render hota hai, React virtual DOM ko diff karta hai aur real DOM mein minimum changes commit karta hai."

---

## 3. Components, JSX aur Props

**Component:** function jo JSX return karta hai. Naam capital se shuru hota hai.

**JSX:** JavaScript mein HTML jaisa syntax. Build ke time ye function calls mein badal jata hai.

**Props:** parent se child ko milne wala **read-only** data. `children` ek special prop hai.

```tsx
// src/components/Card.tsx
type CardProps = {
  title: string
  children: ReactNode
}

export function Card({ title, children }: CardProps) {   // destructuring
  return (
    <section>
      <h2>{title}</h2>
      {children}
    </section>
  )
}
```

**Composition:** `Card` ko pata nahi ki andar kya aayega. Isliye wo kahin bhi reuse ho sakta hai.

**Interview mein bolo:** "Maine `Card` ko composition pattern se banaya hai: `children` prop ke through koi bhi content de sakte hain. React inheritance ke bajaye composition recommend karta hai."

---

## 4. State aur Hooks

**State:** component ki apni memory. Badalne par re-render hota hai.

```tsx
const [count, setCount] = useState(0)
setCount(count + 1)          // ek baar +1
setCount(c => c + 1)         // functional update: hamesha latest value par
```

- State ko seedha mat badlo (**immutability**); hamesha setter use karo.
- Ek event mein kai updates ek hi re-render mein jud jate hain (**automatic batching**).

**Hooks ke rules:** component ya custom hook ke top level par hi call karo; `if` ya loop ke andar nahi, kyunki React hooks ko unke **call order** se pehchanta hai.

| Hook | Kaam |
|---|---|
| `useState` | State rakhna |
| `useEffect` | Render ke baad side effect |
| `useRef` | Value rakhna jo re-render na karaye, ya DOM element pakadna |
| `useContext` | Bina props ke data lena |
| `useMemo` / `useCallback` | Calculation ya function ko cache karna |

**Project mein:** abhi `useQuery` (ek custom hook) use hua hai. `useState` login form mein aayega.

**useEffect ka dependency array:**

| Likha | Kab chalta hai |
|---|---|
| kuch nahi | har render ke baad |
| `[]` | mount par ek baar |
| `[id]` | mount par aur `id` badalne par |

Return kiya hua function **cleanup** hota hai (timer band karna, unsubscribe).

**Interview mein bolo:** "`useEffect` external system se sync karne ke liye hai. Data fetching ke liye maine TanStack Query liya, taaki loading, error, caching aur race condition khud na sambhalni padein."

---

## 5. Conditional rendering

```tsx
// src/features/dashboard/components/BackendStatus.tsx
{isPending && <p>Checking...</p>}
{isError && <p>Not connected</p>}
{!isPending && !isError && <p>Connected</p>}
```

Har data wali screen ke **teen state** socho: loading, error, success.

**List aur key:** list render karte waqt har item ko stable unique `key` do, taaki diffing sahi ho.

---

## 6. TypeScript

**Kya hai:** JavaScript + static types. Galti **compile time** par pakdi jati hai, run time par nahi.

```ts
type CardProps = { title: string }           // object ka shape
function checkBackend(): Promise<boolean>    // async function ka return type
function Box<T>(item: T): T                  // generic: type baad mein tay hota hai
```

| `type` | `interface` |
|---|---|
| Union bhi bana sakte hain (`'a' \| 'b'`) | Extend aur declaration merging |

**Interview mein bolo:** "TypeScript se props aur API response ka contract clear rehta hai, refactoring safe hoti hai aur editor mein autocomplete milta hai."

---

## 7. React Router (client-side routing)

```tsx
// src/app/router.tsx
createBrowserRouter([
  { path: '/', Component: AppLayout,
    children: [{ index: true, Component: DashboardPage }] },
])
```

| Term | Matlab |
|---|---|
| **Nested route** | Layout ke andar page |
| `Outlet` | Layout mein child page ki jagah |
| `index` route | Parent ke URL par default page |
| `NavLink` | Active link ko alag style dene wala link |

**Interview mein bolo:** "Nested routing use ki hai, to sidebar ek baar render hota hai aur sirf `Outlet` ke andar ka page badalta hai, bina full page reload."

---

## 8. TanStack Query (server state)

**Client state vs server state:**
- **Client state:** sirf browser ka, jaise menu khula hai ya band.
- **Server state:** database ka data. Wo purana (**stale**) ho sakta hai.

```tsx
const { isPending, isError } = useQuery({
  queryKey: ['backend-status'],   // cache ki chabi
  queryFn: checkBackend,          // Promise dene wala function
  retry: false,                   // fail hone par dobara koshish nahi
})
```

| Term | Matlab |
|---|---|
| `queryKey` | Cache ki pehchan; badle to naya fetch |
| `staleTime` | Kitni der data fresh maana jaye (default 0) |
| `useMutation` | Data badalne wali call (POST, PUT, DELETE) |
| Invalidation | Badlav ke baad cache ko purana batana, taaki dobara laye |

**Interview mein bolo:** "Server state ke liye TanStack Query use kiya. Wo caching, request deduplication, background refetch aur loading/error state deta hai, isliye Redux mein API data rakhne ki zarurat nahi padi."

---

## 9. Axios

```ts
// src/api/client.ts
export const api = axios.create({ baseURL: '/gw', timeout: 15000 })
```

**Centralised instance** ka faayda: base URL, timeout aur headers ek jagah.

**Interceptor** (step 2 mein): har request mein token jodna, aur `401` aane par token refresh karke request dobara bhejna.

**Axios vs fetch:** Axios `4xx/5xx` par khud error throw karta hai aur JSON khud parse karta hai; `fetch` mein `response.ok` khud check karna padta hai.

---

## 10. Gateway, Proxy aur CORS

```
Browser                 Vite dev server              ASP.NET Core
/gw/work-items   --->   rewrite (gateway.ts)   --->  /api/tasks
```

- **Reverse proxy:** client aur server ke beech ka server jo request aage bhejta hai.
- **Path rewrite:** URL ka naam badalna.
- **Origin:** protocol + host + port. `http://localhost:5173` aur `https://localhost:7071` **alag origin** hain.
- **CORS:** browser ki policy; dusre origin ka response tabhi padhne deta hai jab server ijazat de.

Proxy ke saath browser ko sab **same origin** lagta hai, isliye CORS ka masla nahi.

**Interview mein bolo:** "Frontend relative `/gw` URLs call karta hai. Development mein Vite proxy unhe backend par forward aur rewrite karta hai, production mein yahi kaam nginx karega. Isse environment badalne par frontend code nahi badalta. Ye security layer nahi hai; authorization backend par hi hota hai."

---

## 11. Environment variables

| Cheez | Matlab |
|---|---|
| `BACKEND_URL` | Proxy kis backend par bheje |
| `.env.example` | Sample file, Git mein jati hai |
| `.env.local` | Aapke computer ki value, Git mein **nahi** jati |

Backend ka address badalna ho to `Portal_FE/.env.local` banao:
```
BACKEND_URL=https://localhost:7071
```
Phir `npm run dev` dobara chalao.

> `VITE_` se shuru hone wale variables browser ke code mein chale jate hain. Unme secret kabhi mat rakho.

---

## 12. Vite

| Command | Kaam |
|---|---|
| `npm install` | `package.json` ki libraries download |
| `npm run dev` | Dev server, **HMR** ke saath |
| `npm run build` | Type check + production build `dist/` mein |
| `npm run lint` | Aam galtiyan dhoondhna |

- **HMR (Hot Module Replacement):** file save karte hi bina reload ke update.
- **Bundling / minification:** production mein files jodkar chhoti karna.
- `package-lock.json` exact versions lock karta hai, isliye Git mein rakhte hain.

---

## 13. Folder structure

```
Portal_FE/
  gateway.ts            gateway ke URL names
  vite.config.ts        proxy aur plugins
  src/
    main.tsx            entry point
    app/                providers, router
    api/                Axios instance
    components/         shared components
    layouts/            page ka frame
    features/
      auth/             api.ts, AuthProvider.tsx, schemas.ts, components/, pages/
      tasks/            api.ts, queries.ts, types.ts, components/
      projects/         api.ts, queries.ts, schemas.ts, components/, pages/
      users/            api.ts, queries.ts, schemas.ts, components/, pages/
      dashboard/        components/, pages/, views.ts
```

**Interview mein bolo:** "Feature-based structure use kiya hai. Ek feature ka API, components aur pages saath rehte hain, to project bada hone par bhi code dhoondhna aasaan hai. Isko **separation of concerns** aur **high cohesion** kehte hain."

**Tailwind CSS:** utility-first CSS. Alag CSS file ke bajaye `p-4`, `flex`, `text-xl` jaisi classes.

---

## 14. Interview sawal

**Q. Props aur state mein farak?**
Props parent se aate hain, read-only hain. State component khud sambhalta hai aur badal sakta hai.

**Q. Component re-render kab hota hai?**
Apni state badalne par, parent ke re-render par, ya use hone wale context ke badalne par.

**Q. Re-render kaise kam karein?**
State ko jahan zarurat ho wahin rakho (**colocation**), `React.memo`, `useMemo`, `useCallback`. Pehle measure karo, phir optimise.

**Q. Controlled aur uncontrolled input?**
Controlled mein value React state mein hoti hai; uncontrolled mein DOM mein, jise `ref` se padhte hain.

**Q. Prop drilling kya hai?**
Data ko kai components se guzaarna jinhe uski zarurat nahi. Hal: Context ya composition.

**Q. `key` mein index kyu nahi?**
List ka order badle to React galat item ko purana samajh sakta hai.

**Q. `StrictMode` kya karta hai?**
Sirf development mein components aur effects ko do baar chalata hai, taaki bugs pakde jayein.

**Q. Context aur Redux mein farak?**
Context data pahunchane ka tareeka hai; Redux state management library hai, predictable updates aur devtools ke saath.

**Q. Promise aur async/await?**
Promise future result hai; `async/await` usse seedhe code jaisa likhne ka tareeka hai.

---

## 15. Project chalana

1. Backend: `Portal_BE/WorkERP` folder se `dotnet run --project WorkERP.API --launch-profile https`
2. Frontend: `Portal_FE` folder se `npm install` (pehli baar), phir `npm run dev`
3. Browser: `http://localhost:5173`

Backend `http` wale port par request bhejne se `https` par redirect karta hai, aur proxy ke peeche wo redirect browser mein fail hota hai. Isliye proxy ka default `https://localhost:7071` hai.

---

## 16. Step 2: Login

### Do token

| Token | Kahan rehta hai | Life |
|---|---|---|
| **Access token (JWT)** | JavaScript ki **memory** mein (ek variable) | 15 minute |
| **Refresh token** | **HttpOnly cookie** mein | 7 din |

- `localStorage` isliye nahi: koi bhi script usse padh sakti hai (**XSS** mein token chori).
- `HttpOnly`: JavaScript cookie padh nahi sakti. `Secure`: sirf HTTPS (localhost allowed). `SameSite=Strict`: dusri site se shuru hui request ke saath cookie nahi jati (**CSRF** se bachav).
- XSS phir bhi khatra hai: script token chura na sake, par page khula ho to aapke naam se request bhej sakti hai.

**Interview mein bolo:** "Access token memory mein rakhta hoon aur refresh token HttpOnly, Secure, SameSite cookie mein. Page reload par app `/refresh` call karke session wapas le aata hai."

### Flow

```
App khula      -> POST /session/refresh (cookie apne aap jati hai)
                    mila  -> GET /session/me -> dashboard
                    401   -> login page
Har request    -> interceptor "Authorization: Bearer ..." lagata hai
401 aaya       -> ek baar refresh -> wahi request dobara -> fail ho to login page
Sign out       -> server token cancel + cookie delete -> cache clear
```

### Single-flight refresh (achha interview point)

Backend har refresh par purana token band karke naya deta hai (**rotation**). Purana token dobara aaye to chori samajh kar **saare sessions band** kar deta hai. Isliye do refresh ek saath nahi chalne chahiye:

- Ek tab mein: sab ek hi **promise** ka wait karte hain (`pendingRefresh`).
- Kai tabs mein: browser ka **Web Locks API** (`navigator.locks`), ek time par ek tab.

### React ki nayi cheezein

| Cheez | Kaam | File |
|---|---|---|
| **Context** | Login state poori app ko dena, bina prop drilling | `AuthContext.ts`, `AuthProvider.tsx` |
| **Custom hook** | `useAuth()` se koi bhi component user pooch sakta hai | `useAuth.ts` |
| **useEffect** | App khulte hi session wapas lana | `AuthProvider.tsx` |
| **useCallback / useMemo** | Function aur value har render par naye na banein | `AuthProvider.tsx` |
| **Protected route** | Login nahi to `/login` par bhejna | `RequireAuth.tsx` |
| **react-hook-form** | Form ki value aur errors sambhalna, kam re-render | `LoginForm.tsx` |
| **zod** | Form ke rules; usi se TypeScript type banta hai (`z.infer`) | `schemas.ts` |
| **Axios interceptor** | Har request/response ke beech ka common code | `api/client.ts` |

### Sawal jawab

**Q. Login par countdown kaise bana?**
Server `lockedSeconds` bhejta hai; `useCountdown` hook `setInterval` se har second ghatata hai aur cleanup mein `clearInterval` karta hai. Countdown sirf dikhane ke liye hai, lock server lagata hai.

**Q. Do tabs mein alag users login karein to?**
Refresh cookie poore browser ki ek hoti hai. Refresh par naye token ka user id (`sub`) purane se alag mile to app reload hoti hai, aur request naye user ke naam se nahi bheji jati (`api/session.ts`).

**Q. Project badalne par "Assign to" kyu khali ho jata hai?**
`useWatch` chuna project dekhta hai, us project ke members load hote hain aur list filter hoti hai. Purana chuna user naye project ka member na ho sakta hai, isliye `setValue` se khali karte hain. Rule backend bhi check karta hai.

**Q. Protected route se app secure ho gayi?**
Nahi. Wo sirf UX hai; browser ka code koi bhi badal sakta hai. Asli check backend par `[Authorize]` aur permissions karte hain.

**Q. 401 aur 403 mein farak?**
401: pehchaan nahi hui (token nahi ya expire). 403: pehchaan hui par ijazat nahi.

**Q. Client aur server dono par validation kyu?**
Client par user ko turant batane ke liye, server par security ke liye.

**Q. Infinite refresh loop kaise rokte ho?**
Request par `retried` flag, aur refresh call alag plain Axios se jati hai jisme interceptor nahi hai.

**Q. Logout par `queryClient.clear()` kyu?**
Taaki agle user ko pichle user ka cached data na dikhe.

---

## 17. Step 3: Layout aur Dashboard

### Screen ka dhancha

```
AppLayout
  Sidebar            menu (chhoti screen par button se khulta hai)
  TopBar             naam, role, sign out
  <Outlet />         current page
DashboardPage
  SummaryTiles -> StatTile x 5      ginti (GET /work-items/my/summary)
  MyTasksCard  -> TaskTable         list  (GET /work-items/my?view=&page=)
               -> Pagination
```

### Nayi concepts

| Concept | Matlab | File |
|---|---|---|
| **useQuery** | Server se data + loading, error, cache | `features/tasks/queries.ts` |
| **Query key** | Cache ka naam: `['tasks','my',view,page]`; key badli to naya data | same |
| **placeholderData: keepPreviousData** | Page badalte waqt purana page dikhta rahe, screen na jhapke | same |
| **URL state** (`useSearchParams`) | Chuna view `?view=overdue` mein; reload, Back aur link share chalte hain | `DashboardPage.tsx` |
| **Lifting state up** | Tiles aur list dono ko view chahiye, to state parent mein | `DashboardPage.tsx` |
| **key se reset** | `key={view}` badalte hi component naya, page number 1 | `DashboardPage.tsx` |
| **Responsive design** | Tailwind `md:`, `xl:` = us width se upar ye style | `Sidebar.tsx` |
| **Accessibility** | `aria-pressed`, `aria-label`, `role="alert"`; warning mein rang ke saath sign aur text | `StatTile.tsx` |

### Server state vs client state

| | Kahan | Example |
|---|---|---|
| **Server state** | TanStack Query | tasks, summary |
| **URL state** | address bar | chuna view |
| **UI state** | `useState` | menu khula hai, page number |
| **Global state** | Context | logged-in user |

**Interview mein bolo:** "Server data TanStack Query mein rakhta hoon, use Redux ya useState mein copy nahi karta. Jo filter share ya reload par bachna chahiye wo URL mein rakhta hoon."

### Sawal jawab

**Q. Loading, error aur empty state kyu?**
Teeno alag situation hain; khali screen se user ko pata nahi chalta kya hua.

**Q. Server-side pagination kyu?**
Hazaron rows browser tak lana slow hai; database se sirf ek page aata hai.

**Q. Date "2026-12-31" ko `new Date(text)` se kyu nahi banaya?**
Wo use UTC manta hai, aur kuch time zones mein ek din pehle dikh sakta hai.

### Ek asli bug ki kahani (interview mein kaam aayegi)

`?page=2` bhejne par bhi page 1 aata tha. Controller mein parameter ka naam `page` tha aur query string mein bhi `page`, to **model binding** ne `page.Page` dhoondha aur kuch na milne par default laga diya. Parameter ka naam `paging` karne se theek hua. Sabak: paging ko **page 2** ke saath test karo, sirf page 1 se nahi.

---

## 18. Step 4: Users screen

### Flow

```
UsersPage
  UsersTable            list (GET /people?page=)
  Drawer "New user"     CreateUserForm  -> CredentialsNotice
  Drawer "<name>"       ManageUser: details, role, password, delete
```

### Nayi concepts

| Concept | Matlab | File |
|---|---|---|
| **useMutation** | Data badalne wali call; `isPending`, `error`, `isSuccess` | `features/users/queries.ts` |
| **invalidateQueries** | Badlav ke baad purana cache "stale", list dobara load | same |
| **Custom hook** | Saajha logic ek jagah: `useUserMutation` | same |
| **Native `<dialog>`** | `showModal()` focus andar rakhta hai, Esc se band | `components/Drawer.tsx` |
| **useRef** | DOM element tak pahunchna, bina re-render | same |
| **useEffect cleanup** | Component hatne par `dialog.close()` | same |
| **Variant prop** | Ek `Button`, teen roop: primary, secondary, danger | `components/Button.tsx` |
| **Composition** | `Drawer` ko pata nahi andar kya hai; `children` aata hai | `UsersPage.tsx` |
| **Derived state** | Chune user ka sirf number rakha; object list se nikalta hai | `UsersPage.tsx` |
| **crypto.getRandomValues** | Password ke liye secure random (`Math.random` nahi) | `password.ts` |

### Sawal jawab

**Q. useQuery aur useMutation mein farak?**
`useQuery` data padhta hai, apne aap chalta hai aur cache karta hai. `useMutation` data badalta hai, `mutate()` bulane par chalta hai.

**Q. Save ke baad list kaise update hoti hai?**
`invalidateQueries({ queryKey: ['users'] })`; us key se shuru hone wali saari queries dobara chalti hain.

**Q. Selected user ka poora object state mein kyu nahi rakha?**
Wo purana ho jata. Sirf number rakho, baaki list se nikalo (**single source of truth**).

**Q. Button chhupa diya to security ho gayi?**
Nahi. Backend har request par permission aur "Admin ko sirf Admin" wala rule dobara check karta hai.

**Q. `<div>` ke bajaye `<dialog>` kyu?**
Keyboard aur screen reader ke liye focus, Esc aur backdrop browser khud sambhalta hai.

---

## 19. Step 5: Projects aur Tasks

### Flow

```
TasksPage
  TaskFilterBar     search, status, priority, project, assignee (sab URL mein)
  TaskTable         title par click -> edit; StatusSelect se status badlo
  TaskPanel         Drawer + TaskForm (create aur edit ek hi form)
ProjectsPage        list + ProjectForm; "View tasks" -> /tasks?project=101
```

### Nayi concepts

| Concept | Matlab | File |
|---|---|---|
| **Debounce** | Typing rukne ke 300ms baad hi request | `hooks/useDebounced.ts` |
| **Custom hook for URL** | Filters padhna aur likhna ek jagah | `features/tasks/useTaskFilters.ts` |
| **Reusable form** | `task` prop hai to edit, nahi to create | `TaskForm.tsx` |
| **Controlled vs uncontrolled** | Filter `value` + `onChange` (controlled); form `register` (uncontrolled) | `TaskFilterBar.tsx` |
| **Render prop** | Table ko batana ki status kaise dikhaye | `TaskTable.tsx` (`renderStatus`) |
| **Generic hook** | Har feature ka mutation ek hi code se | `hooks/useApiMutation.ts` |
| **Dependent data** | Lists aane ke baad hi form dikhana | `TaskPanel.tsx` |

### Sawal jawab

**Q. Debounce aur throttle mein farak?**
Debounce: rukne ke baad ek baar. Throttle: chalte hue har fixed time par ek baar.

**Q. `<select>` mein chuni value gayab kyu ho sakti hai?**
Option baad mein aaye to default value match nahi hoti. Isliye list load hone tak form nahi dikhate.

**Q. PUT aur PATCH?**
PUT poora object bhejta hai, PATCH sirf badle fields. Hamari API PUT hai, isliye status badalte waqt bhi baaki fields saath bhejte hain.

**Q. Employee "Assign to" nahi dekhta, to kya wo API se assign kar sakta hai?**
Nahi. `TaskService` backend par `Tasks.Assign` check karta hai.
