import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import { Card } from '../../../components/Card.tsx'
import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { Pagination } from '../../../components/Pagination.tsx'
import { useDebounced } from '../../../hooks/useDebounced.ts'
import { can } from '../../auth/permissions.ts'
import type { User } from '../../auth/types.ts'
import { useAuth } from '../../auth/useAuth.ts'
import { StatusSelect } from '../components/StatusSelect.tsx'
import { TaskFilterBar } from '../components/TaskFilterBar.tsx'
import { TaskPanel } from '../components/TaskPanel.tsx'
import { TaskTable } from '../components/TaskTable.tsx'
import { useTasks } from '../queries.ts'
import type { Task } from '../types.ts'
import { useTaskFilters } from '../useTaskFilters.ts'

function TaskList({ user }: { user: User }) {
  const { filters, page, setParam } = useTaskFilters()
  // null: no panel, 'create': new task, otherwise the task being edited
  const [panel, setPanel] = useState<null | 'create' | Task>(null)
  const search = useDebounced(filters.search)
  const { data, error, isPending, refetch } = useTasks({ ...filters, search }, page)
  const mayUpdate = can(user, 'Tasks.Update')

  return (
    <>
      <div className="mb-6 flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">Tasks</h1>
        {can(user, 'Tasks.Create') && <Button onClick={() => setPanel('create')}>+ New task</Button>}
      </div>

      <TaskFilterBar
        filters={filters}
        onChange={setParam}
        showProjects={can(user, 'Projects.View')}
        showAssignees={can(user, 'Tasks.Assign')}
      />

      <Card title={data ? `Tasks (${data.totalCount})` : 'Tasks'}>
        {isPending && <p className="text-sm text-slate-500">Loading...</p>}
        {error && <ErrorMessage error={error} onRetry={refetch} />}
        {data && data.items.length === 0 && <p className="text-sm text-slate-500">No tasks found.</p>}
        {data && data.items.length > 0 && (
          <TaskTable
            tasks={data.items}
            showAssignee
            onOpen={mayUpdate ? setPanel : undefined}
            renderStatus={mayUpdate ? (task) => <StatusSelect task={task} /> : undefined}
          />
        )}
        {data && (
          <Pagination page={data.page} pageSize={data.pageSize} totalCount={data.totalCount} onChange={(next) => setParam('page', String(next))} />
        )}
      </Card>

      {panel && <TaskPanel task={panel === 'create' ? undefined : panel} user={user} onClose={() => setPanel(null)} />}
    </>
  )
}

export function TasksPage() {
  const { state } = useAuth()
  if (state.status !== 'signedIn') return null

  return can(state.user, 'Tasks.View') ? <TaskList user={state.user} /> : <p className="text-slate-600">You do not have access to tasks.</p>
}
