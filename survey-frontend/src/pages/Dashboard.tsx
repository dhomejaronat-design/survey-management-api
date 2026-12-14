import { useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api'
import type { Survey, User } from '../types'

export default function Dashboard({ user }: { user: User }) {
  const [surveys, setSurveys] = useState<Survey[]>([])
  const [title, setTitle] = useState('')
  const [desc, setDesc] = useState('')
  const [err, setErr] = useState('')

  const load = () => api.mySurveys(user.researcherId).then(setSurveys).catch(e => setErr(e.message))

  useEffect(() => {
    load()
  }, [user.researcherId])

  async function create(e: FormEvent) {
    e.preventDefault()
    await api.createSurvey(user.researcherId, title, desc)
    setTitle('')
    setDesc('')
    load()
  }

  async function remove(s: Survey) {
    if (!confirm(`Delete "${s.title}"?`)) return
    await api.deleteSurvey(s.id)
    load()
  }

  return (
    <>
      <form className="card" onSubmit={create}>
        <h2>New survey</h2>
        <label>Title<input value={title} onChange={e => setTitle(e.target.value)} required /></label>
        <label>Description<textarea value={desc} onChange={e => setDesc(e.target.value)} /></label>
        <button>Create</button>
      </form>

      <h2>My surveys</h2>
      {err && <p className="error">{err}</p>}
      {surveys.length === 0 && <p className="muted">No surveys yet.</p>}
      <ul className="list">
        {surveys.map(s => (
          <li key={s.id} className="card row">
            <div>
              <strong>{s.title}</strong>
              <div className="muted">{new Date(s.createdAt).toLocaleDateString()}</div>
            </div>
            <div className="actions">
              <Link to={`/surveys/${s.id}`}>Edit</Link>
              <Link to={`/take/${s.id}`}>Share link</Link>
              <Link to={`/surveys/${s.id}/results`}>Results</Link>
              <button className="link danger" onClick={() => remove(s)}>Delete</button>
            </div>
          </li>
        ))}
      </ul>
    </>
  )
}
