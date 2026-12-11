import { authHeaders } from '../auth.js'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
class ApiError extends Error { constructor(status, body = null) { super(body?.detail || body?.message || `HTTP ${status}`); this.status = status } }
async function request(path, options = {}) {
  const response = await fetch(`${baseUrl}${path}`, { ...options, headers: { ...authHeaders(), ...(options.headers || {}) } })
  const body = response.status === 204 ? null : await response.json().catch(() => null)
  if (!response.ok) throw new ApiError(response.status, body)
  return body
}
export function getTickets() { return request('/api/requests') }
export function createTicket(body) { return request('/api/requests', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }) }
export function login(body) { return request('/api/auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }) }
export function assignTicket(id, assigneeUserId) { return request(`/api/requests/${id}/assignee`, { method: 'PATCH', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ assigneeUserId }) }) }
export function changeTicketStatus(id, status) { return request(`/api/requests/${id}/status`, { method: 'PATCH', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ status }) }) }
export function errorMessage(err) { if (err.status === 401) return 'Войдите в систему'; if (err.status === 403) return 'Недостаточно прав'; if (err.status === 400) return err.message || 'Проверьте поля'; if (err.status === 500) return 'Сервер не смог обработать запрос'; if (err.status) return `Ошибка сервера (${err.status}): ${err.message}`; return 'Нет связи с сервером' }
