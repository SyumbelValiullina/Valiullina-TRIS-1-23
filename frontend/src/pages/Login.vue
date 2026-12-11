<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/tickets.js'
import { saveSession } from '../auth.js'
const router = useRouter()
const loginValue = ref('customer1')
const password = ref('Passw0rd!')
const error = ref('')
const busy = ref(false)
async function submit() {
  busy.value = true; error.value = ''
  try { const result = await login({ login: loginValue.value, password: password.value }); saveSession(result); router.push('/') }
  catch (e) { error.value = e.status === 401 ? 'Неверный логин или пароль' : e.message || 'Не удалось войти' }
  finally { busy.value = false }
}
</script>
<template>
  <main class="login"><h1>Вход в систему</h1>
    <form @submit.prevent="submit">
      <label for="login">Логин</label><input id="login" v-model.trim="loginValue" autocomplete="username" required>
      <label for="password">Пароль</label><input id="password" v-model="password" type="password" autocomplete="current-password" required>
      <p v-if="error" class="error">{{ error }}</p><button type="submit" :disabled="busy">{{ busy ? 'Входим…' : 'Войти' }}</button>
    </form>
    <p class="hint">Учебные учётные записи: customer1, manager1, executor1, executor2. Пароль: Passw0rd!</p>
  </main>
</template>
<style scoped>
.login{max-width:380px;margin:40px auto}form{display:flex;flex-direction:column;gap:9px}input{padding:9px;border:1px solid #bbb;border-radius:5px}button{padding:10px;cursor:pointer}.error{color:#b00020}.hint{font-size:13px;color:#666;margin-top:18px}
</style>
