import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { projectsApi } from '../services/api'
import useAuthStore from '../store/authStore'
import Navbar from '../components/Navbar'

export default function Dashboard() {
  const navigate = useNavigate()
  const user = useAuthStore((state) => state.user)
  const [projects, setProjects] = useState([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    projectsApi.getAll()
      .then(res => setProjects(res.data))
      .catch(console.error)
      .finally(() => setLoading(false))
  }, [])

  const stats = {
    total: projects.length,
    active: projects.filter(p => p.status === 'Active').length,
    completed: projects.filter(p => p.status === 'Completed').length,
    critical: projects.reduce((acc, p) => acc + (p.criticalPending || 0), 0)
  }

  return (
    <div className="min-h-screen bg-gray-950">
      <Navbar />

      <div className="max-w-7xl mx-auto px-6 py-8">

        {/* Header */}
        <div className="mb-8">
          <h1 className="text-2xl font-bold text-white">
            Bienvenido, {user?.fullName?.split(' ')[0]} 👋
          </h1>
          <p className="text-gray-400 mt-1">Aquí está el resumen de tus proyectos</p>
        </div>

        {/* Stats */}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
          {[
            { label: 'Total Proyectos', value: stats.total, color: 'blue' },
            { label: 'Activos', value: stats.active, color: 'green' },
            { label: 'Completados', value: stats.completed, color: 'purple' },
            { label: 'Críticos Pendientes', value: stats.critical, color: 'red' },
          ].map((stat) => (
            <div key={stat.label} className="bg-gray-900 border border-gray-800 rounded-xl p-5">
              <p className="text-gray-400 text-sm">{stat.label}</p>
              <p className={`text-3xl font-bold mt-1 text-${stat.color}-400`}>{stat.value}</p>
            </div>
          ))}
        </div>

        {/* Proyectos */}
        <div className="bg-gray-900 border border-gray-800 rounded-xl">
          <div className="flex items-center justify-between px-6 py-4 border-b border-gray-800">
            <h2 className="text-white font-semibold">Proyectos recientes</h2>
            <button
              onClick={() => navigate('/projects')}
              className="text-blue-400 hover:text-blue-300 text-sm transition"
            >
              Ver todos →
            </button>
          </div>

          {loading ? (
            <div className="flex items-center justify-center py-16">
              <div className="w-8 h-8 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
            </div>
          ) : projects.length === 0 ? (
            <div className="text-center py-16 text-gray-500">
              No hay proyectos aún
            </div>
          ) : (
            <div className="divide-y divide-gray-800">
              {projects.slice(0, 5).map(project => (
                <div
                  key={project.projectId}
                  onClick={() => navigate(`/projects/${project.projectId}`)}
                  className="px-6 py-4 flex items-center justify-between hover:bg-gray-800/50 cursor-pointer transition"
                >
                  <div className="flex items-center gap-4">
                    <div className="w-10 h-10 bg-blue-600/20 rounded-lg flex items-center justify-center">
                      <span className="text-blue-400 text-xs font-bold">{project.code}</span>
                    </div>
                    <div>
                      <p className="text-white font-medium">{project.name}</p>
                      <p className="text-gray-500 text-sm">
                        {project.teamSize} miembros • {project.totalTasks} tareas
                      </p>
                    </div>
                  </div>
                  <div className="flex items-center gap-3">
                    {project.criticalPending > 0 && (
                      <span className="bg-red-500/10 text-red-400 text-xs px-2 py-1 rounded-full">
                        {project.criticalPending} críticas
                      </span>
                    )}
                    <span className={`text-xs px-3 py-1 rounded-full font-medium ${
                      project.status === 'Active' ? 'bg-green-500/10 text-green-400' :
                      project.status === 'Planning' ? 'bg-yellow-500/10 text-yellow-400' :
                      project.status === 'Completed' ? 'bg-purple-500/10 text-purple-400' :
                      'bg-gray-500/10 text-gray-400'
                    }`}>
                      {project.status}
                    </span>
                    {/* Progress bar */}
                    <div className="hidden md:block w-24">
                      <div className="flex justify-between text-xs text-gray-500 mb-1">
                        <span>{project.completedTasks}/{project.totalTasks}</span>
                        <span>
                          {project.totalTasks > 0
                            ? Math.round((project.completedTasks / project.totalTasks) * 100)
                            : 0}%
                        </span>
                      </div>
                      <div className="w-full bg-gray-700 rounded-full h-1.5">
                        <div
                          className="bg-blue-500 h-1.5 rounded-full transition-all"
                          style={{
                            width: `${project.totalTasks > 0
                              ? (project.completedTasks / project.totalTasks) * 100
                              : 0}%`
                          }}
                        />
                      </div>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  )
}