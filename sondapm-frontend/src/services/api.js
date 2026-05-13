import axios from 'axios'

const API_URL = 'http://localhost:5183/api'

const api = axios.create({
  baseURL: API_URL,
  headers: { 'Content-Type': 'application/json' }
})

// Interceptor — agrega el token JWT automáticamente a cada request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// Interceptor — si el token expira, redirige al login
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

// AUTH
export const authApi = {
  login: (data) => api.post('/Auth/login', data),
  register: (data) => api.post('/Auth/register', data),
}

// PROJECTS
export const projectsApi = {
  getAll: () => api.get('/Projects'),
  getById: (id) => api.get(`/Projects/${id}`),
  getDashboard: (id) => api.get(`/Projects/${id}/dashboard`),
  create: (data) => api.post('/Projects', data),
  updateStatus: (id, status) => api.put(`/Projects/${id}/status`, { status }),
}

// TASKS
export const tasksApi = {
  getByProject: (projectId, filters) => api.get(`/Tasks/project/${projectId}`, { params: filters }),
  getById: (id) => api.get(`/Tasks/${id}`),
  create: (data) => api.post('/Tasks', data),
  updateStatus: (id, data) => api.put(`/Tasks/${id}/status`, data),
  addComment: (id, content) => api.post(`/Tasks/${id}/comments`, { content }),
}

export default api