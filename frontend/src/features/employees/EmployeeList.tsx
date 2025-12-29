import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { employeeService, Employee } from '../../services/employeeService'
import './EmployeeList.css'

// Helper function to convert roleLevel to string
const getRoleLevelString = (roleLevel: string | number): string => {
  if (typeof roleLevel === 'string') {
    return roleLevel
  }
  // Map enum numbers to strings
  const roleMap: Record<number, string> = {
    1: 'Employee',
    2: 'Leader',
    3: 'Director'
  }
  return roleMap[roleLevel] || 'Employee'
}

export const EmployeeList = () => {
  const [employees, setEmployees] = useState<Employee[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    loadEmployees()
  }, [])

  const loadEmployees = async () => {
    try {
      setLoading(true)
      setError('')
      const data = await employeeService.getAll()
      setEmployees(data)
    } catch (err: any) {
      console.error('Error loading employees:', err)
      const errorMessage = err.response?.data?.error || err.message || 'Failed to load employees'
      setError(errorMessage)
      console.error('Error details:', {
        status: err.response?.status,
        data: err.response?.data,
        message: err.message
      })
    } finally {
      setLoading(false)
    }
  }

  if (loading) {
    return <div className="loading">Loading...</div>
  }

  if (error) {
    return <div className="error">{error}</div>
  }

  return (
    <div className="employee-list">
      <div className="employee-list-header">
        <h2>Employees</h2>
        <Link to="/employees/new" className="add-button">
          Add Employee
        </Link>
      </div>
      <table className="employee-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Email</th>
            <th>Document</th>
            <th>Role</th>
            <th>Manager</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {employees.length === 0 ? (
            <tr>
              <td colSpan={6} className="empty-message">
                No employees found
              </td>
            </tr>
          ) : (
            employees.map((employee) => (
              <tr key={employee.id}>
                <td>{`${employee.firstName} ${employee.lastName}`}</td>
                <td>{employee.email}</td>
                <td>{employee.documentNumber}</td>
                <td>
                  {(() => {
                    const roleString = getRoleLevelString(employee.roleLevel)
                    return (
                      <span className={`role-badge role-${roleString.toLowerCase()}`}>
                        {roleString}
                      </span>
                    )
                  })()}
                </td>
                <td>{employee.managerName || '-'}</td>
                <td>
                  <Link
                    to={`/employees/${employee.id}/edit`}
                    className="edit-link"
                  >
                    Edit
                  </Link>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  )
}

