import { Navigate } from 'react-router-dom'
import { useAuthStore } from '../state/authStore'
import { ReactNode, useEffect, useState } from 'react'

interface PrivateRouteProps {
  children: ReactNode
}

export const PrivateRoute = ({ children }: PrivateRouteProps) => {
  const [isChecking, setIsChecking] = useState(true)
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const token = useAuthStore((state) => state.token)

  useEffect(() => {
    // Aguardar um pouco para garantir que o estado foi carregado do localStorage
    const timer = setTimeout(() => {
      setIsChecking(false)
    }, 100)
    return () => clearTimeout(timer)
  }, [])

  if (isChecking) {
    return <div className="loading">Loading...</div>
  }

  if (!isAuthenticated || !token) {
    return <Navigate to="/login" replace />
  }

  return <>{children}</>
}

