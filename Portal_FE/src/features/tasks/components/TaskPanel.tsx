import { ConfirmDelete } from '../../../components/ConfirmDelete.tsx'
import { Drawer } from '../../../components/Drawer.tsx'
import { can } from '../../auth/permissions.ts'
import type { User } from '../../auth/types.ts'
import { useProjectOptions } from '../../projects/queries.ts'
import { useUserOptions } from '../../users/queries.ts'
import { deleteTask } from '../api.ts'
import { useTaskMutation } from '../queries.ts'
import type { Task } from '../types.ts'
import { withCurrent } from '../options.ts'
import { TaskForm } from './TaskForm.tsx'

export function TaskPanel({ task, user, onClose }: { task?: Task; user: User; onClose: () => void }) {
  const mayAssign = can(user, 'Tasks.Assign')
  const mayPickProject = can(user, 'Projects.View')
  const projects = useProjectOptions(mayPickProject)
  const users = useUserOptions(mayAssign)
  const remove = useTaskMutation((number: number) => deleteTask(number))

  // The form reads its values once, so it is shown only when the lists are there
  const loading = (mayPickProject && projects.isPending) || (mayAssign && users.isPending)

  return (
    <Drawer title={task ? `${task.code}` : 'New task'} onClose={onClose}>
      {loading ? (
        <p className="text-sm text-slate-500">Loading...</p>
      ) : (
        <TaskForm
          task={task}
          projects={withCurrent(
            (projects.data ?? []).map((p) => ({ number: p.number, label: p.name })),
            task?.projectNumber,
            task?.projectName,
          )}
          people={mayAssign ? (users.data ?? []) : null}
          onDone={onClose}
        />
      )}

      {task && can(user, 'Tasks.Delete') && (
        <div className="mt-6 border-t border-slate-200 pt-4">
          <ConfirmDelete
            label="Delete task"
            question={`Delete ${task.code}?`}
            error={remove.error}
            pending={remove.isPending}
            onConfirm={() => remove.mutate(task.number, { onSuccess: onClose })}
          />
        </div>
      )}
    </Drawer>
  )
}
