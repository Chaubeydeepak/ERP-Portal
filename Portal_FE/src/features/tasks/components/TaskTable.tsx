import { formatDate, priorityStyles, statusLabels } from '../format.ts'
import type { Task } from '../types.ts'

export function TaskTable({ tasks }: { tasks: Task[] }) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left text-sm">
        <thead className="border-b border-slate-200 text-slate-500">
          <tr>
            <th className="py-2 pr-4 font-medium">Task</th>
            <th className="py-2 pr-4 font-medium">Project</th>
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
                {task.title}
              </td>
              <td className="py-3 pr-4 text-slate-600">{task.projectName ?? '-'}</td>
              <td className="py-3 pr-4">
                <span className={`rounded-full px-2 py-0.5 text-xs font-medium ${priorityStyles[task.priority]}`}>
                  {task.priority}
                </span>
              </td>
              <td className="py-3 pr-4 whitespace-nowrap">{statusLabels[task.status]}</td>
              <td className="py-3 whitespace-nowrap tabular-nums">{formatDate(task.dueDate)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
