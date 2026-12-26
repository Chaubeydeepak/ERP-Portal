import { z } from 'zod'

// The same rules as the backend validators, to show mistakes before sending
export const loginSchema = z.object({
  email: z.email('Enter a valid email'),
  password: z.string().min(1, 'Enter your password'),
})

export const changePasswordSchema = z
  .object({
    currentPassword: z.string().min(1, 'Enter your current password'),
    newPassword: z.string().min(8, 'At least 8 characters').max(72, 'At most 72 characters'),
    confirmPassword: z.string(),
  })
  .refine((v) => v.newPassword === v.confirmPassword, {
    message: 'Passwords do not match',
    path: ['confirmPassword'],
  })
  .refine((v) => v.newPassword !== v.currentPassword, {
    message: 'Choose a password that differs from the current one',
    path: ['newPassword'],
  })

export type LoginValues = z.infer<typeof loginSchema>
export type ChangePasswordValues = z.infer<typeof changePasswordSchema>
