import type { ReactNode } from 'react'
import { formatDate, priorityStyles, statusLabels } from '../format.ts'
import type { Task } from '../types.ts'

type TaskTableProps = {
  tasks: Task[]
  showAssignee?: boolean
  onOpen?: (task: Task) => void // makes the title clickable
  renderStatus?: (task: Task) => ReactNode // replaces the status text
}

export function TaskTable({ tasks, showAssignee, onOpen, renderStatus }: TaskTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left text-sm">
        <thead className="border-b border-slate-200 text-slate-500">
          <tr>
            <th className="py-2 pr-4 font-medium">Task</th>
            <th className="py-2 pr-4 font-medium">Project</th>
            {showAssignee && <th className="py-2 pr-4 font-medium">Assignee</th>}
            <th className="py-2 pr-4 font-medium">Priority</th>
            <th className="py-2 pr-4 font-medium">Status</th>
            <th className="py-2 font-medium">Due</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {tasks.map((task) => (
            <tr key={task.number}>
              <td className="py-3 pr-4">
                <span className="mr-2 whitespace-nowrap text-slate-500">{task.code}</span>
                {onOpen ? (
                  <button type="button" onClick={() => onOpen(task)} className="text-left font-medium text-indigo-700 hover:underline">
                    {task.title}
                  </button>
                ) : (
                  task.title
                )}
              </td>
              <td className="py-3 pr-4 text-slate-600">{task.projectName ?? '-'}</td>
              {showAssignee && <td className="py-3 pr-4 text-slate-600">{task.assigneeName ?? '-'}</td>}
              <td className="py-3 pr-4">
                <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${priorityStyles[task.priority]}`}>
                  {task.priority}
                </span>
              </td>
              <td className="py-3 pr-4 whitespace-nowrap">{renderStatus ? renderStatus(task) : statusLabels[task.status]}</td>
              <td className="py-3 whitespace-nowrap tabular-nums">{formatDate(task.dueDate)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
