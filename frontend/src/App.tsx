import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { Login } from './features/auth/Login'
import { EmployeeList } from './features/employees/EmployeeList'
import { EmployeeForm } from './features/employees/EmployeeForm'
import { PrivateRoute } from './routes/PrivateRoute'
import { useAuthStore } from './state/authStore'
import { ErrorBoundary } from './components/ErrorBoundary'
import './App.css'

function App() {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)

  return (
    <ErrorBoundary>
      <BrowserRouter>
        <div className="app">
          <header className="app-header">
            <h1>Company Employees</h1>
            {isAuthenticated && (
              <button 
                onClick={() => useAuthStore.getState().logout()}
                className="logout-button"
              >
                Logout
              </button>
            )}
          </header>
          <main className="app-main">
            <Routes>
              <Route path="/login" element={<Login />} />
              <Route
                path="/employees"
                element={
                  <PrivateRoute>
                    <EmployeeList />
                  </PrivateRoute>
                }
              />
              <Route
                path="/employees/new"
                element={
                  <PrivateRoute>
                    <EmployeeForm />
                  </PrivateRoute>
                }
              />
              <Route
                path="/employees/:id/edit"
                element={
                  <PrivateRoute>
                    <EmployeeForm />
                  </PrivateRoute>
                }
              />
              <Route path="/" element={<Navigate to="/employees" replace />} />
            </Routes>
          </main>
        </div>
      </BrowserRouter>
    </ErrorBoundary>
  )
}

export default App

