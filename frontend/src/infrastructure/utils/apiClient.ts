import axios from 'axios'
import router from '@/application/router'

function getTokenFromCookie(): string | null {
  const match = document.cookie.match(/(?:^|; )token=([^;]*)/)
  return match ? match[1] ?? null : null
}

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

apiClient.interceptors.request.use(config => {
  const token = getTokenFromCookie()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

apiClient.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      document.cookie = 'token=; path=/; max-age=0'
      localStorage.removeItem('role')
      router.push('/login')
    }
    return Promise.reject(error)
  }
)

export default apiClient
