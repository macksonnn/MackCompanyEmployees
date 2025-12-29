import { create } from 'zustand'
import { persist, createJSONStorage } from 'zustand/middleware'

interface AuthState {
  token: string | null
  userId: string | null
  roleLevel: string | null
  isAuthenticated: boolean
  login: (token: string, userId: string, roleLevel: string) => void
  logout: () => void
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      userId: null,
      roleLevel: null,
      isAuthenticated: false,
      login: (token, userId, roleLevel) => {
        set({
          token,
          userId,
          roleLevel,
          isAuthenticated: true,
        })
      },
      logout: () => {
        set({
          token: null,
          userId: null,
          roleLevel: null,
          isAuthenticated: false,
        })
      },
    }),
    {
      name: 'auth-storage',
      storage: createJSONStorage(() => localStorage),
    }
  )
)

