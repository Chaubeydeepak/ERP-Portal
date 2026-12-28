import { createContext } from 'react'
import type { User } from './types.ts'

export type AuthState =
  | { status: 'loading' }
  | { status: 'guest' }
  | { status: 'signedIn'; user: User; mustChangePassword: boolean }

export type AuthContextValue = {
  state: AuthState
  login: (email: string, password: string) => Promise<void>
  changeOwnPassword: (currentPassword: string, newPassword: string) => Promise<void>
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | null>(null)
