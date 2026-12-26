// The "wrapper API". The browser calls the names on the left, the backend gets the names on the right.
// When the app is deployed, nginx must use the same list.
const routes: [frontend: string, backend: string][] = [
  // the longer path must come before the shorter one
  ['/gw/session/signin', '/api/auth/login'],
  ['/gw/session', '/api/auth'],
  ['/gw/people', '/api/users'],
  ['/gw/access', '/api/roles'],
  ['/gw/spaces', '/api/projects'],
  ['/gw/work-items', '/api/tasks'],
  ['/gw/history', '/api/audit-logs'],
]

export function toBackendPath(path: string): string {
  for (const [frontend, backend] of routes) {
    // match whole words only: "/gw/people" must not match "/gw/peoples"
    const rest = path.slice(frontend.length)
    if (path.startsWith(frontend) && (rest === '' || rest.startsWith('/') || rest.startsWith('?'))) {
      return backend + rest
    }
  }
  return path
}
