import { z } from 'zod'

export const projectSchema = z.object({
  name: z.string().trim().min(1, 'Enter the name').max(150, 'At most 150 characters'),
  description: z.string().trim().max(1000, 'At most 1000 characters'),
})

export type ProjectValues = z.infer<typeof projectSchema>
