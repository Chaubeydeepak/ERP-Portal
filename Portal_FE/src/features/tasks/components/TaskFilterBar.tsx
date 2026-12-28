import { useProjectOptions } from '../../projects/queries.ts'
import { useUserOptions } from '../../users/queries.ts'
import { statusLabels } from '../format.ts'
import { taskPriorities, taskStatuses, type TaskFilters } from '../types.ts'

type TaskFilterBarProps = {
  filters: TaskFilters
  onChange: (name: string, value: string) => void
  showProjects: boolean
  showAssignees: boolean
}

const inputClass = 'rounded-md border border-slate-300 bg-white px-3 py-2 text-sm'

export function TaskFilterBar({ filters, onChange, showProjects, showAssignees }: TaskFilterBarProps) {
  const projects = useProjectOptions(showProjects)
  const users = useUserOptions(showAssignees)

  return (
    <div className="mb-4 flex flex-wrap gap-3">
      <input
        type="search"
        aria-label="Search tasks"
        placeholder="Search title or WERP-12"
        className={`${inputClass} w-64`}
        value={filters.search ?? ''}
        onChange={(event) => onChange('search', event.target.value)}
      />
      <select aria-label="Status" className={inputClass} value={filters.status ?? ''} onChange={(e) => onChange('status', e.target.value)}>
        <option value="">All statuses</option>
        {taskStatuses.map((status) => (
          <option key={status} value={status}>
            {statusLabels[status]}
          </option>
        ))}
      </select>
      <select aria-label="Priority" className={inputClass} value={filters.priority ?? ''} onChange={(e) => onChange('priority', e.target.value)}>
        <option value="">All priorities</option>
        {taskPriorities.map((priority) => (
          <option key={priority}>{priority}</option>
        ))}
      </select>
      {showProjects && (
        <select aria-label="Project" className={inputClass} value={filters.projectNumber ?? ''} onChange={(e) => onChange('project', e.target.value)}>
          <option value="">All projects</option>
          {projects.data?.map((project) => (
            <option key={project.number} value={project.number}>
              {project.name}
            </option>
          ))}
        </select>
      )}
      {showAssignees && (
        <select aria-label="Assignee" className={inputClass} value={filters.assigneeNumber ?? ''} onChange={(e) => onChange('assignee', e.target.value)}>
          <option value="">Everyone</option>
          {users.data?.map((user) => (
            <option key={user.number} value={user.number}>
              {user.fullName}
            </option>
          ))}
        </select>
      )}
    </div>
  )
}
