import api from './api'

export interface RelèveNote {
  id: number
  content: string
  turno: string
  createdByUserName: string
  createdAt: string
  isArchived: boolean
}

export interface RelèveItem {
  id: number
  description: string
  turno: string
  createdByUserName: string
  createdAt: string
  isDone: boolean
  doneAt?: string
  doneByUserName?: string
  isArchived: boolean
}

export interface RelèveCurrent {
  turno: string
  notes: RelèveNote[]
  items: RelèveItem[]
}

export const releveApi = {
  getCurrent: () =>
    api.get<RelèveCurrent>('/relève/current').then(r => r.data),
  addNote: (content: string) =>
    api.post<RelèveNote>('/relève/note', { content }).then(r => r.data),
  archiveNote: (id: number) =>
    api.patch(`/relève/note/${id}/archive`).then(r => r.data),
  addItem: (description: string) =>
    api.post<RelèveItem>('/relève/item', { description }).then(r => r.data),
  markDone: (id: number) =>
    api.patch(`/relève/item/${id}/done`).then(r => r.data),
}