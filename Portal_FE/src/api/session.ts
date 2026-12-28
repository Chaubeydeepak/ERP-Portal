import axios from 'axios'

export type Session = {
  accessToken: string
  accessTokenExpiresAt: string
  mustChangePassword: boolean
}

// The access token lives only in memory: it is gone on reload and no storage holds it.
// The refresh token is in an HttpOnly cookie that JavaScript cannot read.
let accessToken: string | null = null
let pendingRefresh: Promise<Session | null> | null = null
let onExpired: () => void = () => {}

export const getAccessToken = () => accessToken

export const setAccessToken = (token: string | null) => {
  accessToken = token
}

// The app tells us what to do when the login cannot be renewed
export const setSessionExpiredHandler = (handler: () => void) => {
  onExpired = handler
}

export const expireSession = () => {
  accessToken = null
  onExpired()
}

// The user id written inside the token. Only used to notice a change; the backend checks the token.
function userIdOf(token: string): string {
  const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
  return (JSON.parse(atob(payload)) as { sub: string }).sub
}

async function requestNewSession(): Promise<Session | null> {
  try {
    // plain axios, not "api", so this call never triggers another refresh
    const { data } = await axios.post<Session>('/gw/session/refresh', null, { timeout: 15000 })
    // The browser has one cookie for all tabs. If another tab logged in as someone else,
    // this screen belongs to the old user: load the app again and send nothing as the new one.
    if (accessToken && userIdOf(accessToken) !== userIdOf(data.accessToken)) {
      window.location.reload()
      return new Promise<never>(() => {})
    }

    accessToken = data.accessToken
    return data
  } catch {
    accessToken = null
    return null
  }
}

// A refresh token works only once, so two refresh calls must never run at the same time.
// pendingRefresh covers one tab, the browser lock covers several tabs.
export function refreshSession(): Promise<Session | null> {
  pendingRefresh ??= (
    navigator.locks ? navigator.locks.request('workerp-refresh', requestNewSession) : requestNewSession()
  ).finally(() => {
    pendingRefresh = null
  })

  return pendingRefresh
}
