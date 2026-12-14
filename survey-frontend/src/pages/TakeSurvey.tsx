import { useEffect, useState, type FormEvent } from 'react'
import { useParams } from 'react-router-dom'
import { api } from '../api'
import type { Answer, FullSurvey } from '../types'

export default function TakeSurvey() {
  const id = Number(useParams().id)
  const [survey, setSurvey] = useState<FullSurvey | null>(null)
  const [answers, setAnswers] = useState<Record<number, Answer>>({})
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [err, setErr] = useState('')
  const [done, setDone] = useState(false)

  useEffect(() => {
    api.fullSurvey(id).then(setSurvey).catch(e => setErr(e.message))
  }, [id])

  const set = (qid: number, a: Partial<Answer>) => setAnswers(prev => ({ ...prev, [qid]: { questionId: qid, ...a } }))

  async function submit(e: FormEvent) {
    e.preventDefault()
    setErr('')
    try {
      await api.submit(id, name, email, Object.values(answers))
      setDone(true)
    } catch (ex) {
      setErr((ex as Error).message)
    }
  }

  if (done) return <div className="card narrow"><h1>Thanks!</h1><p>Your response was saved.</p></div>
  if (!survey) return <p className="muted">{err || 'Loading...'}</p>

  return (
    <form className="card" onSubmit={submit}>
      <h1>{survey.title}</h1>
      {survey.description && <p className="muted">{survey.description}</p>}

      <label>Your name (optional)<input value={name} onChange={e => setName(e.target.value)} /></label>
      <label>Your email (optional)<input type="email" value={email} onChange={e => setEmail(e.target.value)} /></label>

      {survey.questions.map((q, i) => (
        <fieldset key={q.id}>
          <legend>
            {i + 1}. {q.questionText} {q.isRequired && <span className="tag">required</span>}
          </legend>

          {q.questionOptions.length > 0 &&
            q.questionOptions.map(o => (
              <label key={o.id} className="check">
                <input
                  type="radio"
                  name={`q${q.id}`}
                  required={q.isRequired}
                  checked={answers[q.id]?.selectedOptionId === o.id}
                  onChange={() => set(q.id, { selectedOptionId: o.id })}
                />
                {o.optionText}
              </label>
            ))}

          {q.questionType === 'Rating' && (
            <div className="scale">
              {[1, 2, 3, 4, 5].map(n => (
                <label key={n}>
                  <input
                    type="radio"
                    name={`q${q.id}`}
                    required={q.isRequired}
                    checked={answers[q.id]?.answerText === String(n)}
                    onChange={() => set(q.id, { answerText: String(n) })}
                  />
                  {n}
                </label>
              ))}
            </div>
          )}

          {q.questionType === 'Text' && (
            <textarea
              required={q.isRequired}
              value={answers[q.id]?.answerText ?? ''}
              onChange={e => set(q.id, { answerText: e.target.value })}
            />
          )}
        </fieldset>
      ))}

      {err && <p className="error">{err}</p>}
      <button>Submit</button>
    </form>
  )
}
