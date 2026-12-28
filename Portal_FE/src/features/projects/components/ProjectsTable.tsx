import { Link } from 'react-router'
import type { Project } from '../types.ts'

type ProjectsTableProps = {
  projects: Project[]
  onEdit?: (project: Project) => void
}

export function ProjectsTable({ projects, onEdit }: ProjectsTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left text-sm">
        <thead className="border-b border-slate-200 text-slate-500">
          <tr>
            <th className="py-2 pr-4 font-medium">No</th>
            <th className="py-2 pr-4 font-medium">Name</th>
            <th className="py-2 pr-4 font-medium">Description</th>
            <th className="py-2">
              <span className="sr-only">Actions</span>
            </th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {projects.map((project) => (
            <tr key={project.number}>
              <td className="py-3 pr-4 text-slate-500">{project.number}</td>
              <td className="py-3 pr-4 font-medium">{project.name}</td>
              <td className="py-3 pr-4 text-slate-600">{project.description ?? '-'}</td>
              <td className="py-3 text-right whitespace-nowrap">
                <Link to={`/tasks?project=${project.number}`} className="text-indigo-600 hover:underline">
                  View tasks
                </Link>
                {onEdit && (
                  <button type="button" onClick={() => onEdit(project)} className="ml-4 font-medium text-indigo-600 hover:underline">
                    Edit
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
