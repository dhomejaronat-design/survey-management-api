import type { User } from './types'

const key = 'survey-user'

export function getUser(): User | null {
  const raw = localStorage.getItem(key)
  return raw ? (JSON.parse(raw) as User) : null
}

export function setUser(u: User | null) {
  if (u) localStorage.setItem(key, JSON.stringify(u))
  else localStorage.removeItem(key)
}
