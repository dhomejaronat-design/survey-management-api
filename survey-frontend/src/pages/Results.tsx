import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api'
import type { QuestionStats, Summary } from '../types'

export default function Results() {
  const id = Number(useParams().id)
  const [sum, setSum] = useState<Summary | null>(null)
  const [stats, setStats] = useState<QuestionStats[]>([])
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.all([api.summary(id), api.stats(id)])
      .then(([s, q]) => {
        setSum(s)
        setStats(q)
      })
      .catch(e => setErr(e.message))
  }, [id])

  if (!sum) return <p className="muted">{err || 'Loading...'}</p>

  return (
    <>
      <p><Link to={`/surveys/${id}`}>Back to survey</Link></p>
      <h1>Results</h1>

      <div className="stats">
        <div className="card"><span>{sum.totalResponses}</span>responses</div>
        <div className="card"><span>{sum.completionRate.toFixed(0)}%</span>completion rate</div>
        <div className="card"><span>{sum.averageRating ? sum.averageRating.toFixed(1) : '-'}</span>average rating</div>
      </div>

      {stats.map(q => (
        <div key={q.questionId} className="card">
          <h3>{q.questionText}</h3>

          {q.options && <Bars options={q.options} />}

          {q.questionType === 'Rating' && <p>Average score: <strong>{(q.averageScore ?? 0).toFixed(1)}</strong> / 5</p>}

          {q.answers && (
            q.answers.filter(Boolean).length === 0
              ? <p className="muted">No answers yet.</p>
              : <ul>{q.answers.filter(Boolean).map((a, i) => <li key={i}>{a}</li>)}</ul>
          )}
        </div>
      ))}
    </>
  )
}

function Bars({ options }: { options: NonNullable<QuestionStats['options']> }) {
  const total = options.reduce((n, o) => n + o.count, 0)
  return (
    <div className="bars">
      {options.map(o => {
        const pct = total ? (o.count / total) * 100 : 0
        return (
          <div key={o.optionId} className="bar">
            <span>{o.optionText}</span>
            <div className="track"><div className="fill" style={{ width: `${pct}%` }} /></div>
            <span>{o.count}</span>
          </div>
        )
      })}
    </div>
  )
}
