import { updateTask } from '../api.ts'
import { toChanges } from '../changes.ts'
import { statusLabels } from '../format.ts'
import { useTaskMutation } from '../queries.ts'
import { taskStatuses, type Task, type TaskStatus } from '../types.ts'
import { FormError } from '../../../components/FormError.tsx'

// Changes the status directly in the table
export function StatusSelect({ task }: { task: Task }) {
  const save = useTaskMutation((status: TaskStatus) => updateTask(task.number, { ...toChanges(task), status }))

  return (
    <>
      <select
        aria-label={`Status of ${task.code}`}
        className="rounded-md border border-slate-300 bg-white px-2 py-1"
        // while saving, show the chosen value
        value={save.isPending ? save.variables : task.status}
        disabled={save.isPending}
        onChange={(event) => save.mutate(event.target.value as TaskStatus)}
      >
        {taskStatuses.map((status) => (
          <option key={status} value={status}>
            {statusLabels[status]}
          </option>
        ))}
      </select>
      <FormError error={save.error} />
    </>
  )
}
