import { useState } from 'react'
import { Card } from '../../../components/Card.tsx'
import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { Pagination } from '../../../components/Pagination.tsx'
import { TaskTable } from '../../tasks/components/TaskTable.tsx'
import { useMyTasks } from '../../tasks/queries.ts'
import type { TaskView } from '../../tasks/types.ts'
import { views } from '../views.ts'

export function MyTasksCard({ view }: { view: TaskView }) {
  const [page, setPage] = useState(1)
  const { data, error, isPending, refetch } = useMyTasks(view, page)
  const { label, empty } = views.find((v) => v.view === view)!

  return (
    <Card title={`My tasks: ${label}`}>
      {isPending && <p className="text-sm text-slate-500">Loading...</p>}
      {error && <ErrorMessage error={error} onRetry={refetch} />}
      {data && data.items.length === 0 && <p className="text-sm text-slate-500">{empty}</p>}
      {data && data.items.length > 0 && (
        <>
          <TaskTable tasks={data.items} />
          <Pagination page={data.page} pageSize={data.pageSize} totalCount={data.totalCount} onChange={setPage} />
        </>
      )}
    </Card>
  )
}
