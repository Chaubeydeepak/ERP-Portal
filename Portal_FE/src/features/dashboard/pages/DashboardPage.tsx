import { useSearchParams } from 'react-router'
import { can } from '../../auth/permissions.ts'
import { useAuth } from '../../auth/useAuth.ts'
import { MyTasksCard } from '../components/MyTasksCard.tsx'
import { SummaryTiles } from '../components/SummaryTiles.tsx'
import { views } from '../views.ts'

export function DashboardPage() {
  const { state } = useAuth()
  const [params, setParams] = useSearchParams()
  if (state.status !== 'signedIn') return null

  // The chosen view lives in the URL (?view=overdue), so reload and Back keep it
  const view = views.find((v) => v.view === params.get('view'))?.view ?? 'all'

  return (
    <>
      <h1 className="mb-6 text-2xl font-semibold">Welcome, {state.user.name}</h1>

      {can(state.user, 'Tasks.View') ? (
        <div className="space-y-6">
          <SummaryTiles selected={view} onSelect={(next) => setParams(next === 'all' ? {} : { view: next })} />
          {/* a new key makes a new component, so the page number starts at 1 again */}
          <MyTasksCard key={view} view={view} />
        </div>
      ) : (
        <p className="text-slate-600">You do not have access to tasks. Ask your Admin.</p>
      )}
    </>
  )
}
