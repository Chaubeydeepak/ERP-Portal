export type Project = {
  number: number
  name: string
  description: string | null
}

export type ProjectInput = {
  name: string
  description: string | null
}

export type Member = {
  number: number
  fullName: string
  role: string
}
