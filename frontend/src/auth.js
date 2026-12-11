import { ref } from 'vue'

const stored = (() => { try { return JSON.parse(localStorage.getItem('businessHelpUser') || 'null') } catch { return null } })()
export const currentUser = ref(stored)
export function saveSession(data) { currentUser.value = data; localStorage.setItem('businessHelpUser', JSON.stringify(data)) }
export function clearSession() { currentUser.value = null; localStorage.removeItem('businessHelpUser') }
export function authHeaders() { return currentUser.value?.token ? { Authorization: `Bearer ${currentUser.value.token}` } : {} }
