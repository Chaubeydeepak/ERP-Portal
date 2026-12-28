import { zodResolver } from '@hookform/resolvers/zod'
import { useForm, useWatch } from 'react-hook-form'
import { Button } from '../../../components/Button.tsx'
import { FormError } from '../../../components/FormError.tsx'
import { SelectField } from '../../../components/SelectField.tsx'
import { TextAreaField } from '../../../components/TextAreaField.tsx'
import { TextField } from '../../../components/TextField.tsx'
import { useProjectMembers } from '../../projects/queries.ts'
import type { UserOption } from '../../users/api.ts'
import { createTask, updateTask } from '../api.ts'
import { statusLabels } from '../format.ts'
import { withCurrent, type Option } from '../options.ts'
import { useTaskMutation } from '../queries.ts'
import { taskSchema, type TaskFormValues } from '../schemas.ts'
import { taskPriorities, taskStatuses, taskTypes, type Task } from '../types.ts'

type TaskFormProps = {
  task?: Task // without it the form creates a new task
  projects: Option[]
  people: UserOption[] | null // whom this user may assign to; null: may not assign
  onDone: () => void
}

export function TaskForm({ task, projects, people, onDone }: TaskFormProps) {
  const { register, handleSubmit, setValue, control, formState } = useForm<TaskFormValues>({
    resolver: zodResolver(taskSchema),
    defaultValues: {
      title: task?.title ?? '',
      description: task?.description ?? '',
      status: task?.status ?? 'Todo',
      priority: task?.priority ?? 'Medium',
      type: task?.type ?? 'General',
      dueDate: task?.dueDate ?? '',
      projectNumber: String(task?.projectNumber ?? ''),
      assigneeNumber: String(task?.assigneeNumber ?? ''),
    },
  })

  // With a project only its members (and Admins) can be chosen
  const projectNumber = Number(useWatch({ control, name: 'projectNumber' })) || null
  const members = useProjectMembers(people ? projectNumber : null)
  const unchanged = projectNumber === (task?.projectNumber ?? null)
  const allowed =
    people?.filter((p) => !projectNumber || p.role === 'Admin' || members.data?.some((m) => m.number === p.number)) ?? []
  const assignees = people
    ? withCurrent(
        allowed.map((p) => ({ number: p.number, label: p.fullName })),
        unchanged ? task?.assigneeNumber : null,
        task?.assigneeName,
      )
    : null

  const save = useTaskMutation(({ status, ...values }: TaskFormValues) => {
    const input = {
      ...values,
      description: values.description || null,
      dueDate: values.dueDate || null,
      projectNumber: values.projectNumber ? Number(values.projectNumber) : null,
      // a user who cannot assign sends the old value (the backend keeps it)
      assigneeNumber: assignees ? Number(values.assigneeNumber) || null : (task?.assigneeNumber ?? null),
    }
    // a new task always starts as Todo
    return task ? updateTask(task.number, { ...input, status }) : createTask(input)
  })
  const { errors } = formState

  return (
    <form onSubmit={handleSubmit((values) => save.mutate(values, { onSuccess: onDone }))} noValidate>
      <TextField label="Title" error={errors.title?.message} {...register('title')} />
      <TextAreaField label="Description (optional)" error={errors.description?.message} {...register('description')} />
      <SelectField
        label="Project"
        // another project has other members, so the assignee is chosen again
        {...register('projectNumber', { onChange: () => setValue('assigneeNumber', '') })}
      >
        <option value="">No project</option>
        {projects.map((p) => (
          <option key={p.number} value={p.number}>
            {p.label}
          </option>
        ))}
      </SelectField>
      {assignees && (
        <SelectField label="Assign to" {...register('assigneeNumber')}>
          <option value="">Nobody</option>
          {assignees.map((user) => (
            <option key={user.number} value={user.number}>
              {user.label}
            </option>
          ))}
        </SelectField>
      )}
      {assignees && projectNumber && (
        <p className="-mt-2 mb-4 text-xs text-slate-500">Only members of the project are listed.</p>
      )}
      <div className="grid grid-cols-2 gap-x-3">
        <SelectField label="Priority" {...register('priority')}>
          {taskPriorities.map((priority) => (
            <option key={priority}>{priority}</option>
          ))}
        </SelectField>
        <SelectField label="Type" {...register('type')}>
          {taskTypes.map((type) => (
            <option key={type}>{type}</option>
          ))}
        </SelectField>
        {task && (
          <SelectField label="Status" {...register('status')}>
            {taskStatuses.map((status) => (
              <option key={status} value={status}>
                {statusLabels[status]}
              </option>
            ))}
          </SelectField>
        )}
        <TextField label="Due date" type="date" {...register('dueDate')} />
      </div>
      <FormError error={save.error} />
      <div className="flex justify-end gap-3">
        <Button variant="secondary" onClick={onDone}>
          Cancel
        </Button>
        <Button type="submit" disabled={save.isPending}>
          {task ? 'Save task' : 'Create task'}
        </Button>
      </div>
    </form>
  )
}
