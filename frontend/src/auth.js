import { ref } from 'vue'

const stored = (() => {
  try {
    return JSON.parse(localStorage.getItem('businessHelpUser') || 'null')
  } catch {
    return null
  }
})()

export const currentUser = ref(stored)

export function saveSession(data) {
  const session = { ...data.user, token: data.token }
  currentUser.value = session
  localStorage.setItem('businessHelpUser', JSON.stringify(session))
}

export function clearSession() {
  currentUser.value = null
  localStorage.removeItem('businessHelpUser')
}

export function authHeaders() {
  return currentUser.value?.token
    ? { Authorization: `Bearer ${currentUser.value.token}` }
    : {}
}