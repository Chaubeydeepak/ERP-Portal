export const roleNames = ['Admin', 'Manager', 'Employee'] as const

export type User = {
  number: number
  fullName: string
  email: string
  phoneNumber: string | null
  isActive: boolean
  mustChangePassword: boolean
  roles: string[]
}

export type Credentials = {
  email: string
  password: string
}
