<script setup>
import { useRouter } from 'vue-router'
import { currentUser, clearSession } from '../auth.js'
const router = useRouter()
function logout() { clearSession(); router.push('/login') }
</script>
<template>
  <header>
    <router-link to="/">Список заявок</router-link>
    <router-link v-if="currentUser?.role === 'Customer'" to="/new">Создать заявку</router-link>
    <span v-if="currentUser">{{ currentUser.name }} ({{ currentUser.role }})</span>
    <router-link v-if="!currentUser" to="/login">Вход</router-link>
    <button v-else type="button" @click="logout">Выйти</button>
  </header>
</template>
<style scoped>
header{display:flex;align-items:center;gap:14px;margin-bottom:20px;flex-wrap:wrap}header span{margin-left:auto;color:#555}button{cursor:pointer}
</style>
