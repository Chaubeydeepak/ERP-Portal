import axios from 'axios'

// Every API call goes through this one object
export const api = axios.create({
  baseURL: '/gw',
  timeout: 15000,
})
