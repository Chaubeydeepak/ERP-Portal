import { useContext } from 'react'
import { AuthContext } from './AuthContext.ts'

// Custom hook: any component can ask who is logged in
export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider')
  return context
}
