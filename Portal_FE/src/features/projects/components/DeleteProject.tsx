import { ConfirmDelete } from '../../../components/ConfirmDelete.tsx'
import { deleteProject } from '../api.ts'
import { useProjectMutation } from '../queries.ts'
import type { Project } from '../types.ts'

export function DeleteProject({ project, onDeleted }: { project: Project; onDeleted: () => void }) {
  const remove = useProjectMutation(() => deleteProject(project.number))

  return (
    <ConfirmDelete
      label="Delete project"
      question={`Delete the project ${project.name}?`}
      error={remove.error}
      pending={remove.isPending}
      onConfirm={() => remove.mutate(undefined, { onSuccess: onDeleted })}
    />
  )
}
