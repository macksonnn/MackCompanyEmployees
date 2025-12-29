import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { employeeService, CreateEmployeeRequest, UpdateEmployeeRequest } from '../../services/employeeService'
import { useAuthStore } from '../../state/authStore'
import './EmployeeForm.css'

export const EmployeeForm = () => {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const isEditMode = !!id
  const currentUserRole = useAuthStore((state) => state.roleLevel)

  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    documentNumber: '',
    birthDate: '',
    password: '',
    roleLevel: 'Employee' as 'Employee' | 'Leader' | 'Director',
    managerId: '',
    phones: [''],
  })

  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [managers, setManagers] = useState<Array<{ id: string; name: string }>>([])

  useEffect(() => {
    if (isEditMode) {
      loadEmployee()
    }
    loadManagers()
  }, [id])

  const loadEmployee = async () => {
    if (!id) return
    try {
      const employee = await employeeService.getById(id)
      setFormData({
        firstName: employee.firstName,
        lastName: employee.lastName,
        email: employee.email,
        documentNumber: employee.documentNumber,
        birthDate: employee.birthDate.split('T')[0],
        password: '',
        roleLevel: employee.roleLevel,
        managerId: employee.managerId || '',
        phones: employee.phones.length > 0 ? employee.phones : [''],
      })
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to load employee')
    }
  }

  const loadManagers = async () => {
    try {
      const employees = await employeeService.getAll()
      setManagers(
        employees
          .filter((e) => e.roleLevel === 'Leader' || e.roleLevel === 'Director')
          .map((e) => ({ id: e.id, name: `${e.firstName} ${e.lastName}` }))
      )
    } catch (err) {
      console.error('Failed to load managers', err)
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError('')
    setLoading(true)

    try {
      if (isEditMode && id) {
        const updateData: UpdateEmployeeRequest = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          email: formData.email,
          birthDate: formData.birthDate,
          managerId: formData.managerId || undefined,
          phones: formData.phones.filter((p) => p.trim() !== ''),
        }
        await employeeService.update(id, updateData)
      } else {
        if (!formData.password) {
          setError('Password is required')
          setLoading(false)
          return
        }
        const createData: CreateEmployeeRequest = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          email: formData.email,
          documentNumber: formData.documentNumber,
          birthDate: formData.birthDate,
          password: formData.password,
          roleLevel: formData.roleLevel,
          managerId: formData.managerId || undefined,
          phones: formData.phones.filter((p) => p.trim() !== ''),
        }
        await employeeService.create(createData)
      }
      navigate('/employees')
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to save employee')
    } finally {
      setLoading(false)
    }
  }

  const addPhoneField = () => {
    setFormData({ ...formData, phones: [...formData.phones, ''] })
  }

  const removePhoneField = (index: number) => {
    setFormData({
      ...formData,
      phones: formData.phones.filter((_, i) => i !== index),
    })
  }

  const updatePhone = (index: number, value: string) => {
    const newPhones = [...formData.phones]
    newPhones[index] = value
    setFormData({ ...formData, phones: newPhones })
  }

  const canCreateRole = (role: string) => {
    if (currentUserRole === 'Director') return true
    if (currentUserRole === 'Leader') return role !== 'Director'
    if (currentUserRole === 'Employee') return role === 'Employee'
    return false
  }

  return (
    <div className="employee-form-container">
      <div className="employee-form-card">
        <h2>{isEditMode ? 'Edit Employee' : 'Create Employee'}</h2>
        <form onSubmit={handleSubmit}>
          <div className="form-row">
            <div className="form-group">
              <label htmlFor="firstName">First Name *</label>
              <input
                type="text"
                id="firstName"
                value={formData.firstName}
                onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                required
                disabled={loading}
              />
            </div>
            <div className="form-group">
              <label htmlFor="lastName">Last Name *</label>
              <input
                type="text"
                id="lastName"
                value={formData.lastName}
                onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                required
                disabled={loading}
              />
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="email">Email *</label>
            <input
              type="email"
              id="email"
              value={formData.email}
              onChange={(e) => setFormData({ ...formData, email: e.target.value })}
              required
              disabled={loading}
            />
          </div>

          {!isEditMode && (
            <div className="form-group">
              <label htmlFor="documentNumber">Document Number *</label>
              <input
                type="text"
                id="documentNumber"
                value={formData.documentNumber}
                onChange={(e) => setFormData({ ...formData, documentNumber: e.target.value })}
                required
                disabled={loading}
              />
            </div>
          )}

          <div className="form-group">
            <label htmlFor="birthDate">Birth Date *</label>
            <input
              type="date"
              id="birthDate"
              value={formData.birthDate}
              onChange={(e) => setFormData({ ...formData, birthDate: e.target.value })}
              required
              disabled={loading}
            />
          </div>

          {!isEditMode && (
            <>
              <div className="form-group">
                <label htmlFor="password">Password *</label>
                <input
                  type="password"
                  id="password"
                  value={formData.password}
                  onChange={(e) => setFormData({ ...formData, password: e.target.value })}
                  required
                  disabled={loading}
                />
              </div>

              <div className="form-group">
                <label htmlFor="roleLevel">Role Level *</label>
                <select
                  id="roleLevel"
                  value={formData.roleLevel}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      roleLevel: e.target.value as 'Employee' | 'Leader' | 'Director',
                    })
                  }
                  disabled={loading}
                >
                  {['Employee', 'Leader', 'Director'].map((role) => (
                    <option key={role} value={role} disabled={!canCreateRole(role)}>
                      {role} {!canCreateRole(role) && '(Not allowed)'}
                    </option>
                  ))}
                </select>
              </div>
            </>
          )}

          <div className="form-group">
            <label htmlFor="managerId">Manager</label>
            <select
              id="managerId"
              value={formData.managerId}
              onChange={(e) => setFormData({ ...formData, managerId: e.target.value })}
              disabled={loading}
            >
              <option value="">None</option>
              {managers.map((manager) => (
                <option key={manager.id} value={manager.id}>
                  {manager.name}
                </option>
              ))}
            </select>
          </div>

          <div className="form-group">
            <label>Phones</label>
            {formData.phones.map((phone, index) => (
              <div key={index} className="phone-input-group">
                <input
                  type="tel"
                  value={phone}
                  onChange={(e) => updatePhone(index, e.target.value)}
                  placeholder="Phone number"
                  disabled={loading}
                />
                {formData.phones.length > 1 && (
                  <button
                    type="button"
                    onClick={() => removePhoneField(index)}
                    className="remove-phone-button"
                    disabled={loading}
                  >
                    Remove
                  </button>
                )}
              </div>
            ))}
            <button
              type="button"
              onClick={addPhoneField}
              className="add-phone-button"
              disabled={loading}
            >
              Add Phone
            </button>
          </div>

          {error && <div className="error-message">{error}</div>}

          <div className="form-actions">
            <button
              type="button"
              onClick={() => navigate('/employees')}
              className="cancel-button"
              disabled={loading}
            >
              Cancel
            </button>
            <button type="submit" disabled={loading} className="submit-button">
              {loading ? 'Saving...' : isEditMode ? 'Update' : 'Create'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}

