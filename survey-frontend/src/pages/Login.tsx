import { useState, type FormEvent } from 'react'
import { api } from '../api'
import type { User } from '../types'

export default function Login({ onLogin }: { onLogin: (u: User) => void }) {
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [pw, setPw] = useState('')
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(e: FormEvent) {
    e.preventDefault()
    setErr('')
    setBusy(true)
    try {
      if (mode === 'register') await api.register(name, email, pw)
      onLogin(await api.login(email, pw))
    } catch (ex) {
      setErr((ex as Error).message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <form className="card narrow" onSubmit={submit}>
      <h1>{mode === 'login' ? 'Log in' : 'Create an account'}</h1>
      {mode === 'register' && (
        <label>Full name<input value={name} onChange={e => setName(e.target.value)} required /></label>
      )}
      <label>Email<input type="email" value={email} onChange={e => setEmail(e.target.value)} required /></label>
      <label>
        Password
        <input type="password" value={pw} onChange={e => setPw(e.target.value)} minLength={8} required />
      </label>
      {err && <p className="error">{err}</p>}
      <button disabled={busy}>{mode === 'login' ? 'Log in' : 'Sign up'}</button>
      <button type="button" className="link" onClick={() => setMode(mode === 'login' ? 'register' : 'login')}>
        {mode === 'login' ? 'No account? Sign up' : 'Have an account? Log in'}
      </button>
    </form>
  )
}
