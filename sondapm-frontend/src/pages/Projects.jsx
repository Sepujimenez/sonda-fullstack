import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { projectsApi } from '../services/api'
import Navbar from '../components/Navbar'

export default function Projects() {
  const navigate = useNavigate()
  const [projects, setProjects] = useState([])
  const [loading, setLoading] = useState(true)
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({
    name: '', description: '', priority: 'Medium',
    startDate: '', endDate: '', budget: ''
  })

  useEffect(() => {
    loadProjects()
  }, [])

  const loadProjects = () => {
    projectsApi.getAll()
      .then(res => setProjects(res.data))
      .catch(console.error)
      .finally(() => setLoading(false))
  }

  const handleCreate = async (e) => {
    e.preventDefault()
    try {
      await projectsApi.create({
        ...form,
        startDate: form.startDate,
        endDate: form.endDate || null,
        budget: form.budget ? parseFloat(form.budget) : null
      })
      setShowForm(false)
      setForm({ name: '', description: '', priority: 'Medium', startDate: '', endDate: '', budget: '' })
      loadProjects()
    } catch (err) {
      console.error(err)
    }
  }

  return (
    <div className="min-h-screen bg-gray-950">
      <Navbar />

      <div className="max-w-7xl mx-auto px-6 py-8">

        {/* Header */}
        <div className="flex items-center justify-between mb-8">
          <div>
            <h1 className="text-2xl font-bold text-white">Proyectos</h1>
            <p className="text-gray-400 mt-1">{projects.length} proyectos en total</p>
          </div>
          <button
            onClick={() => setShowForm(!showForm)}
            className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition"
          >
            + Nuevo Proyecto
          </button>
        </div>

        {/* Formulario crear proyecto */}
        {showForm && (
          <div className="bg-gray-900 border border-gray-800 rounded-xl p-6 mb-6">
            <h3 className="text-white font-semibold mb-4">Crear nuevo proyecto</h3>
            <form onSubmit={handleCreate} className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="md:col-span-2">
                <label className="block text-sm text-gray-400 mb-1">Nombre *</label>
                <input
                  value={form.name}
                  onChange={e => setForm({ ...form, name: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                  placeholder="Nombre del proyecto"
                  required
                />
              </div>
              <div className="md:col-span-2">
                <label className="block text-sm text-gray-400 mb-1">Descripción</label>
                <textarea
                  value={form.description}
                  onChange={e => setForm({ ...form, description: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                  rows={2}
                  placeholder="Descripción del proyecto"
                />
              </div>
              <div>
                <label className="block text-sm text-gray-400 mb-1">Prioridad</label>
                <select
                  value={form.priority}
                  onChange={e => setForm({ ...form, priority: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                >
                  <option>Low</option>
                  <option>Medium</option>
                  <option>High</option>
                  <option>Critical</option>
                </select>
              </div>
              <div>
                <label className="block text-sm text-gray-400 mb-1">Presupuesto</label>
                <input
                  type="number"
                  value={form.budget}
                  onChange={e => setForm({ ...form, budget: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                  placeholder="0"
                />
              </div>
              <div>
                <label className="block text-sm text-gray-400 mb-1">Fecha inicio *</label>
                <input
                  type="date"
                  value={form.startDate}
                  onChange={e => setForm({ ...form, startDate: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                  required
                />
              </div>
              <div>
                <label className="block text-sm text-gray-400 mb-1">Fecha fin</label>
                <input
                  type="date"
                  value={form.endDate}
                  onChange={e => setForm({ ...form, endDate: e.target.value })}
                  className="w-full bg-gray-800 border border-gray-700 text-white rounded-lg px-4 py-2.5 focus:outline-none focus:border-blue-500"
                />
              </div>
              <div className="md:col-span-2 flex gap-3 justify-end">
                <button
                  type="button"
                  onClick={() => setShowForm(false)}
                  className="px-4 py-2 text-gray-400 hover:text-white text-sm transition"
                >
                  Cancelar
                </button>
                <button
                  type="submit"
                  className="bg-blue-600 hover:bg-blue-700 text-white px-6 py-2 rounded-lg text-sm font-medium transition"
                >
                  Crear Proyecto
                </button>
              </div>
            </form>
          </div>
        )}

        {/* Lista proyectos */}
        {loading ? (
          <div className="flex justify-center py-16">
            <div className="w-8 h-8 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {projects.map(project => (
              <div
                key={project.projectId}
                onClick={() => navigate(`/projects/${project.projectId}`)}
                className="bg-gray-900 border border-gray-800 hover:border-gray-700 rounded-xl p-5 cursor-pointer transition"
              >
                <div className="flex items-start justify-between mb-3">
                  <div>
                    <span className="text-blue-400 text-xs font-mono">{project.code}</span>
                    <h3 className="text-white font-semibold mt-0.5">{project.name}</h3>
                  </div>
                  <span className={`text-xs px-2 py-1 rounded-full ${
                    project.priority === 'Critical' ? 'bg-red-500/10 text-red-400' :
                    project.priority === 'High' ? 'bg-orange-500/10 text-orange-400' :
                    project.priority === 'Medium' ? 'bg-yellow-500/10 text-yellow-400' :
                    'bg-gray-500/10 text-gray-400'
                  }`}>
                    {project.priority}
                  </span>
                </div>

                <div className="flex items-center gap-4 text-sm text-gray-500 mb-4">
                  <span>👥 {project.teamSize}</span>
                  <span>✅ {project.completedTasks}/{project.totalTasks}</span>
                  {project.criticalPending > 0 && (
                    <span className="text-red-400">🔴 {project.criticalPending}</span>
                  )}
                </div>

                <div className="w-full bg-gray-800 rounded-full h-1.5">
                  <div
                    className="bg-blue-500 h-1.5 rounded-full"
                    style={{
                      width: `${project.totalTasks > 0
                        ? (project.completedTasks / project.totalTasks) * 100
                        : 0}%`
                    }}
                  />
                </div>

                <div className="flex items-center justify-between mt-3">
                  <span className={`text-xs px-2 py-1 rounded-full ${
                    project.status === 'Active' ? 'bg-green-500/10 text-green-400' :
                    project.status === 'Planning' ? 'bg-yellow-500/10 text-yellow-400' :
                    project.status === 'Completed' ? 'bg-purple-500/10 text-purple-400' :
                    'bg-gray-500/10 text-gray-400'
                  }`}>
                    {project.status}
                  </span>
                  <span className="text-gray-600 text-xs">
                    {project.startDate}
                  </span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}