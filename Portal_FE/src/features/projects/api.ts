import { api } from '../../api/client.ts'
import type { Paged } from '../tasks/types.ts'
import type { Member, Project, ProjectInput } from './types.ts'

export async function getProjects(page: number, pageSize: number): Promise<Paged<Project>> {
  const { data } = await api.get<Paged<Project>>('/spaces', { params: { page, pageSize } })
  return data
}

export async function createProject(project: ProjectInput): Promise<void> {
  await api.post('/spaces', project)
}

export async function updateProject(number: number, project: ProjectInput): Promise<void> {
  await api.put(`/spaces/${number}`, project)
}

export async function deleteProject(number: number): Promise<void> {
  await api.delete(`/spaces/${number}`)
}

export async function getMembers(number: number): Promise<Member[]> {
  const { data } = await api.get<Member[]>(`/spaces/${number}/members`)
  return data
}

export async function setMembers(number: number, userNumbers: number[]): Promise<void> {
  await api.put(`/spaces/${number}/members`, { userNumbers })
}
