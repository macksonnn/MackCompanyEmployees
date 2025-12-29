import { httpClient } from './http'

export interface Employee {
  id: string
  firstName: string
  lastName: string
  email: string
  documentNumber: string
  birthDate: string
  roleLevel: 'Employee' | 'Leader' | 'Director' | number
  managerId?: string
  managerName?: string
  phones: string[]
  createdAt: string
  updatedAt?: string
}

export interface CreateEmployeeRequest {
  firstName: string
  lastName: string
  email: string
  documentNumber: string
  birthDate: string
  password: string
  roleLevel: 'Employee' | 'Leader' | 'Director'
  managerId?: string
  phones: string[]
}

export interface UpdateEmployeeRequest {
  firstName: string
  lastName: string
  email: string
  birthDate: string
  managerId?: string
  phones: string[]
}

export const employeeService = {
  getAll: async (): Promise<Employee[]> => {
    const response = await httpClient.get<Employee[]>('/api/employees')
    return response.data
  },

  getById: async (id: string): Promise<Employee> => {
    const response = await httpClient.get<Employee>(`/api/employees/${id}`)
    return response.data
  },

  create: async (employee: CreateEmployeeRequest): Promise<Employee> => {
    const response = await httpClient.post<Employee>('/api/employees', employee)
    return response.data
  },

  update: async (id: string, employee: UpdateEmployeeRequest): Promise<Employee> => {
    const response = await httpClient.put<Employee>(`/api/employees/${id}`, employee)
    return response.data
  },

  delete: async (id: string): Promise<void> => {
    await httpClient.delete(`/api/employees/${id}`)
  },
}

