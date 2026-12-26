import { useAuth } from '../features/auth/useAuth.ts'

export function TopBar({ onMenu }: { onMenu: () => void }) {
  const { state, logout } = useAuth()
  if (state.status !== 'signedIn') return null

  return (
    <header className="flex items-center gap-4 border-b border-slate-200 bg-white px-4 py-3 md:px-8">
      <button type="button" onClick={onMenu} aria-label="Open menu" className="text-2xl leading-none md:hidden">
        ☰
      </button>
      <span className="ml-auto text-sm">
        {state.user.name} <span className="text-slate-500">({state.user.roles.join(', ')})</span>
      </span>
      <button type="button" onClick={logout} className="text-sm font-medium text-indigo-600 hover:underline">
        Sign out
      </button>
    </header>
  )
}
