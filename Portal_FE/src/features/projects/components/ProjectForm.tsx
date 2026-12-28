import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { FormError } from '../../../components/FormError.tsx'
import { TextAreaField } from '../../../components/TextAreaField.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { createProject, updateProject } from '../api.ts'
import { useProjectMutation } from '../queries.ts'
import { projectSchema, type ProjectValues } from '../schemas.ts'
import type { Project } from '../types.ts'

// One form for both: without a project it creates, with a project it edits
export function ProjectForm({ project, onDone }: { project?: Project; onDone: () => void }) {
  const { register, handleSubmit, formState } = useForm<ProjectValues>({
    resolver: zodResolver(projectSchema),
    defaultValues: { name: project?.name ?? '', description: project?.description ?? '' },
  })
  const save = useProjectMutation((values: ProjectValues) => {
    const input = { name: values.name, description: values.description || null }
    return project ? updateProject(project.number, input) : createProject(input)
  })

  return (
    <form onSubmit={handleSubmit((values) => save.mutate(values, { onSuccess: onDone }))} noValidate>
      <TextField label="Name" error={formState.errors.name?.message} {...register('name')} />
      <TextAreaField label="Description (optional)" error={formState.errors.description?.message} {...register('description')} />
      <FormError error={save.error} />
      <div className="flex justify-end gap-3">
        <Button variant="secondary" onClick={onDone}>
          Cancel
        </Button>
        <Button type="submit" disabled={save.isPending}>
          {project ? 'Save project' : 'Create project'}
        </Button>
      </div>
    </form>
  )
}
