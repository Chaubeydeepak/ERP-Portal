import { z } from 'zod'

// The same rules as the backend validators
const fullName = z.string().trim().min(1, 'Enter the name').max(150, 'At most 150 characters')
const phoneNumber = z.string().trim().max(20, 'At most 20 characters')
const role = z.string({ error: 'Choose a role' }).min(1, 'Choose a role') // one user has one role
const temporaryPassword = z.string().min(8, 'At least 8 characters').max(72, 'At most 72 characters')

export const createUserSchema = z.object({
  fullName,
  email: z.email('Enter a valid email').max(256),
  phoneNumber,
  temporaryPassword,
  role,
})
export const editUserSchema = z.object({ fullName, phoneNumber, isActive: z.boolean() })
export const roleSchema = z.object({ role })
export const passwordSchema = z.object({ temporaryPassword })

export type CreateUserValues = z.infer<typeof createUserSchema>
export type EditUserValues = z.infer<typeof editUserSchema>
export type RoleValues = z.infer<typeof roleSchema>
export type PasswordValues = z.infer<typeof passwordSchema>
