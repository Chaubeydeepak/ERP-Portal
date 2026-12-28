# WorkERP Frontend

React + TypeScript + Vite + Tailwind CSS. TanStack Query (server data), React Router, react-hook-form + zod (forms), Axios.

```
npm install
npm run dev      # http://localhost:5173
npm run build    # type check + production build
npm run lint
```

The backend must be running with its `https` profile (https://localhost:7071). To use another address, set `BACKEND_URL` in `.env.local` (see `.env.example`).

## Routes

| URL | Screen |
|---|---|
| `/login` | Sign in |
| `/change-password` | Change password |
| `/` | Dashboard |
| `/tasks` | Tasks: search, filters, create, edit, assign |
| `/projects` | Projects |
| `/users` | Users and roles |

## Wrapper API

The browser calls `/gw/...`; `gateway.ts` maps these names to the backend's `/api/...`.

See [LEARNING-NOTES.md](LEARNING-NOTES.md) for how it works, and [architecture.md](../Portal_BE/WorkERP/architecture.md) for the folders.
