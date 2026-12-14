export type QType = 'MultipleChoice' | 'YesNo' | 'Rating' | 'Text'

export interface User {
  researcherId: number
  fullName: string
  email: string
}

export interface Survey {
  id: number
  title: string
  description?: string | null
  researcherId: number
  createdAt: string
}

export interface Option {
  id: number
  optionText: string
}

export interface Question {
  id: number
  questionText: string
  questionType: QType
  isRequired: boolean
  orderNumber: number
  questionOptions: Option[]
}

export interface FullSurvey extends Survey {
  questions: Question[]
}

export interface Answer {
  questionId: number
  answerText?: string
  selectedOptionId?: number
}

export interface Summary {
  surveyId: number
  totalResponses: number
  totalQuestions: number
  completionRate: number
  averageRating: number
}

export interface QuestionStats {
  questionId: number
  questionText: string
  questionType: QType
  options?: { optionId: number; optionText: string; count: number }[]
  averageScore?: number
  answers?: (string | null)[]
}
