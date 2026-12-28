import { useQueryClient } from '@tanstack/react-query'
import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { refreshSession, setAccessToken, setSessionExpiredHandler, type Session } from '../../api/session.ts'
import { changePassword, getMe, signIn, signOut } from './api.ts'
import { AuthContext, type AuthState } from './AuthContext.ts'

// Holds the login state and shares it with the whole app
export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>({ status: 'loading' })
  const queryClient = useQueryClient()

  const becomeGuest = useCallback(() => {
    setAccessToken(null)
    queryClient.clear() // the next user must not see cached data of this one
    setState({ status: 'guest' })
  }, [queryClient])

  const start = useCallback(async (session: Session) => {
    setAccessToken(session.accessToken)
    const user = await getMe()
    setState({ status: 'signedIn', user, mustChangePassword: session.mustChangePassword })
  }, [])

  // On page load: if the cookie is still valid, we are still logged in
  useEffect(() => {
    setSessionExpiredHandler(becomeGuest)

    refreshSession()
      .then((session) => (session ? start(session) : becomeGuest()))
      .catch(becomeGuest)
  }, [becomeGuest, start])

  const value = useMemo(
    () => ({
      state,
      login: async (email: string, password: string) => start(await signIn(email, password)),
      changeOwnPassword: async (currentPassword: string, newPassword: string) =>
        start(await changePassword(currentPassword, newPassword)),
      logout: async () => {
        // leave the app even if the server cannot be reached
        await signOut().catch(() => {})
        becomeGuest()
      },
    }),
    [state, start, becomeGuest],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
