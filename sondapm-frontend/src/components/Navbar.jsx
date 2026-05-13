import { useNavigate, Link } from 'react-router-dom'
import useAuthStore from '../store/authStore'

export default function Navbar() {
  const navigate = useNavigate()
  const user = useAuthStore((state) => state.user)
  const logout = useAuthStore((state) => state.logout)

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <nav className="bg-gray-900 border-b border-gray-800 px-6 py-4">
      <div className="max-w-7xl mx-auto flex items-center justify-between">

        {/* Logo */}
        <div className="flex items-center gap-6">
          <Link to="/dashboard" className="flex items-center gap-2">
            <div className="w-8 h-8 bg-blue-600 rounded-lg flex items-center justify-center">
              <span className="text-white font-bold text-sm">S</span>
            </div>
            <span className="text-white font-bold text-lg">SondaPM</span>
          </Link>

          {/* Links */}
          <div className="hidden md:flex items-center gap-1">
            <Link
              to="/dashboard"
              className="text-gray-400 hover:text-white hover:bg-gray-800 px-3 py-2 rounded-lg text-sm transition"
            >
              Dashboard
            </Link>
            <Link
              to="/projects"
              className="text-gray-400 hover:text-white hover:bg-gray-800 px-3 py-2 rounded-lg text-sm transition"
            >
              Proyectos
            </Link>
          </div>
        </div>

        {/* User */}
        <div className="flex items-center gap-3">
          <div className="hidden md:block text-right">
            <p className="text-white text-sm font-medium">{user?.fullName}</p>
            <p className="text-gray-500 text-xs">{user?.role} • {user?.department}</p>
          </div>
          <div className="w-9 h-9 bg-blue-600 rounded-full flex items-center justify-center">
            <span className="text-white text-sm font-bold">
              {user?.fullName?.charAt(0).toUpperCase()}
            </span>
          </div>
          <button
            onClick={handleLogout}
            className="text-gray-400 hover:text-red-400 text-sm transition ml-2"
          >
            Salir
          </button>
        </div>

      </div>
    </nav>
  )
}