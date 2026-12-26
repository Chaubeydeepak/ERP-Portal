import axios, { type InternalAxiosRequestConfig } from 'axios'
import { expireSession, getAccessToken, refreshSession } from './session.ts'

// Every API call goes through this one object
export const api = axios.create({
  baseURL: '/gw',
  timeout: 15000,
})

// Before each request: add the access token
api.interceptors.request.use((config) => {
  const token = getAccessToken()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

type RetriableRequest = InternalAxiosRequestConfig & { retried?: boolean }

// After a 401: get a new token once, then send the same request again
api.interceptors.response.use(undefined, async (error: unknown) => {
  if (!axios.isAxiosError(error) || error.response?.status !== 401) throw error

  const request = error.config as RetriableRequest | undefined
  // a wrong password on the login call is also a 401, and must not start a refresh
  if (!request || request.retried || request.url === '/session/signin') throw error

  request.retried = true
  const session = await refreshSession()

  if (!session) {
    expireSession()
    throw error
  }

  return api(request)
})
