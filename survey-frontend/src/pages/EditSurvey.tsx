import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api'
import type { FullSurvey, QType } from '../types'

const types: { value: QType; label: string }[] = [
  { value: 'MultipleChoice', label: 'Multiple choice' },
  { value: 'YesNo', label: 'Yes / No' },
  { value: 'Rating', label: 'Rating (1 to 5)' },
  { value: 'Text', label: 'Text' },
]

export default function EditSurvey() {
  const id = Number(useParams().id)
  const [survey, setSurvey] = useState<FullSurvey | null>(null)
  const [text, setText] = useState('')
  const [type, setType] = useState<QType>('MultipleChoice')
  const [required, setRequired] = useState(false)
  const [opts, setOpts] = useState('')
  const [err, setErr] = useState('')

  const load = () => api.fullSurvey(id).then(setSurvey).catch(e => setErr(e.message))

  useEffect(() => {
    load()
  }, [id])

  async function addQuestion(e: FormEvent) {
    e.preventDefault()
    setErr('')
    try {
      const order = (survey?.questions.length ?? 0) + 1
      const q = await api.addQuestion(id, text, type, required, order)
      const options =
        type === 'YesNo' ? ['Yes', 'No'] : type === 'MultipleChoice' ? opts.split('\n').map(o => o.trim()).filter(Boolean) : []
      for (const o of options) await api.addOption(q.id, o)
      setText('')
      setOpts('')
      setRequired(false)
      load()
    } catch (ex) {
      setErr((ex as Error).message)
    }
  }

  async function removeQuestion(qid: number) {
    await api.deleteQuestion(qid)
    load()
  }

  if (!survey) return <p className="muted">{err || 'Loading...'}</p>

  return (
    <>
      <h1>{survey.title}</h1>
      {survey.description && <p className="muted">{survey.description}</p>}
      <p>
        <Link to={`/take/${id}`}>Open the survey form</Link> · <Link to={`/surveys/${id}/results`}>See results</Link>
      </p>

      <ol className="list">
        {survey.questions.map(q => (
          <li key={q.id} className="card row">
            <div>
              <strong>{q.questionText}</strong> {q.isRequired && <span className="tag">required</span>}
              <div className="muted">
                {types.find(t => t.value === q.questionType)?.label ?? q.questionType}
                {q.questionOptions.length > 0 && `: ${q.questionOptions.map(o => o.optionText).join(', ')}`}
              </div>
            </div>
            <button className="link danger" onClick={() => removeQuestion(q.id)}>Remove</button>
          </li>
        ))}
      </ol>

      <form className="card" onSubmit={addQuestion}>
        <h2>Add a question</h2>
        <label>Question<input value={text} onChange={e => setText(e.target.value)} required /></label>
        <label>
          Type
          <select value={type} onChange={e => setType(e.target.value as QType)}>
            {types.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
          </select>
        </label>
        {type === 'MultipleChoice' && (
          <label>
            Options (one per line)
            <textarea value={opts} onChange={e => setOpts(e.target.value)} rows={4} required />
          </label>
        )}
        <label className="check">
          <input type="checkbox" checked={required} onChange={e => setRequired(e.target.checked)} /> Required
        </label>
        {err && <p className="error">{err}</p>}
        <button>Add question</button>
      </form>
    </>
  )
}
