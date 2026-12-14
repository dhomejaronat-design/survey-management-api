import type { Answer, FullSurvey, QType, QuestionStats, Summary, Survey, User } from './types'

const base = import.meta.env.VITE_API_URL ?? 'http://localhost:5154'

async function req<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  const res = await fetch(`${base}/api${path}`, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  })
  const data = await res.json().catch(() => null)
  if (!res.ok) throw new Error(data?.message ?? `Request failed (${res.status})`)
  return data as T
}

export const api = {
  register: (fullName: string, email: string, password: string) =>
    req<{ researcherId: number }>('/Researcher/register', 'POST', { fullName, email, password }),
  login: (email: string, password: string) =>
    req<User>('/Researcher/login', 'POST', { email, password }),

  mySurveys: (researcherId: number) => req<Survey[]>(`/Survey/researcher/${researcherId}`),
  createSurvey: (researcherId: number, title: string, description: string) =>
    req<Survey>('/Survey', 'POST', { researcherId, title, description }),
  deleteSurvey: (id: number) => req(`/Survey/${id}`, 'DELETE'),
  fullSurvey: (id: number) => req<FullSurvey>(`/Survey/full/${id}`),

  addQuestion: (surveyId: number, questionText: string, questionType: QType, isRequired: boolean, orderNumber: number) =>
    req<{ id: number }>('/Question', 'POST', { surveyId, questionText, questionType, isRequired, orderNumber }),
  deleteQuestion: (id: number) => req(`/Question/${id}`, 'DELETE'),
  addOption: (questionId: number, optionText: string) =>
    req('/QuestionOption', 'POST', { questionId, optionText }),

  submit: (surveyId: number, participantName: string, participantEmail: string, answers: Answer[]) =>
    req('/Response', 'POST', { surveyId, participantName, participantEmail, answers }),

  summary: (id: number) => req<Summary>(`/Analytics/survey/${id}`),
  stats: (id: number) => req<QuestionStats[]>(`/Analytics/survey/${id}/questions`),
}
