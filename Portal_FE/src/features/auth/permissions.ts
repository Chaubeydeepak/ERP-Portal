import type { User } from './types.ts'

// Same rule as the backend: an Admin may do everything
export const can = (user: User, permission: string) =>
  user.roles.includes('Admin') || user.permissions.includes(permission)
