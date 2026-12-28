import { z } from 'zod'
import { taskPriorities, taskStatuses, taskTypes } from './types.ts'

// Inputs and selects give text; empty text means "nothing chosen"
export const taskSchema = z.object({
  title: z.string().trim().min(1, 'Enter a title').max(200, 'At most 200 characters'),
  description: z.string().trim().max(4000, 'At most 4000 characters'),
  status: z.enum(taskStatuses),
  priority: z.enum(taskPriorities),
  type: z.enum(taskTypes),
  dueDate: z.string(),
  projectNumber: z.string(),
  assigneeNumber: z.string(),
})

export type TaskFormValues = z.infer<typeof taskSchema>
