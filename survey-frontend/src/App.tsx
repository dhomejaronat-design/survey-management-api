import { useState } from 'react'
import { Link, Navigate, Route, Routes, useNavigate } from 'react-router-dom'
import { getUser, setUser } from './auth'
import type { User } from './types'
import Login from './pages/Login'
import Dashboard from './pages/Dashboard'
import EditSurvey from './pages/EditSurvey'
import TakeSurvey from './pages/TakeSurvey'
import Results from './pages/Results'

export default function App() {
  const [user, setU] = useState<User | null>(getUser())
  const nav = useNavigate()

  function login(u: User) {
    setUser(u)
    setU(u)
    nav('/')
  }

  function logout() {
    setUser(null)
    setU(null)
    nav('/login')
  }

  return (
    <>
      <header>
        <Link to="/" className="brand">Survey Manager</Link>
        {user && (
          <span>
            {user.fullName} <button className="link" onClick={logout}>Log out</button>
          </span>
        )}
      </header>
      <main>
        <Routes>
          <Route path="/login" element={<Login onLogin={login} />} />
          <Route path="/take/:id" element={<TakeSurvey />} />
          <Route path="/" element={user ? <Dashboard user={user} /> : <Navigate to="/login" />} />
          <Route path="/surveys/:id" element={user ? <EditSurvey /> : <Navigate to="/login" />} />
          <Route path="/surveys/:id/results" element={user ? <Results /> : <Navigate to="/login" />} />
          <Route path="*" element={<Navigate to="/" />} />
        </Routes>
      </main>
    </>
  )
}
