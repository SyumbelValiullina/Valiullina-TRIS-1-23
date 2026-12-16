<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { items } from '../ticketsStore.js'
import { getTickets, errorMessage, assignTicket, changeTicketStatus } from '../api/tickets.js'
import { currentUser } from '../auth.js'
import TicketTable from '../components/TicketTable.vue'

const router = useRouter()
const state = ref('loading')
const errorText = ref('')
const selectedAssignees = reactive({})

async function load() {
  state.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    state.value = data.length === 0 ? 'empty' : 'data'
  } catch (err) {
    if (err.status === 401) {
      router.push('/login')
      return
    }
    errorText.value = errorMessage(err)
    state.value = 'error'
  }
}

async function assign(item, userId) {
  try {
    await assignTicket(item.id, Number(userId))
    await load()
  } catch (e) {
    errorText.value = errorMessage(e)
  }
}

async function change(item, status) {
  try {
    await changeTicketStatus(item.id, status)
    await load()
  } catch (e) {
    errorText.value = errorMessage(e)
  }
}

onMounted(load)
</script>

<template>
  <main>
    <h1>Заявки на услуги</h1>

    <p v-if="state === 'loading'">Загрузка…</p>
    <p v-else-if="state === 'empty'">Записей пока нет</p>

    <div v-else-if="state === 'data'">
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Номер</th>
            <th>Тема</th>
            <th>Описание</th>
            <th>Категория</th>
            <th>Статус</th>
            <th>Автор</th>
            <th>Исполнитель</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in items" :key="item.id">
            <td>{{ item.id }}</td>
            <td>{{ item.number }}</td>
            <td>{{ item.title }}</td>
            <td>{{ item.description }}</td>
            <td>{{ item.categoryId }}</td>
            <td>{{ item.status }}</td>
            <td>{{ item.createdByUserId }}</td>
            <td>{{ item.assigneeUserId ?? 'Не назначен' }}</td>
            <td>
              <template v-if="currentUser?.role === 'Manager' && item.status === 'New'">
                <select v-model="selectedAssignees[item.id]">
                  <option value="2">Исполнитель Иванов (2)</option>
                  <option value="3">Исполнитель Петрова (3)</option>
                </select>
                <button @click="assign(item, selectedAssignees[item.id] || 2)">Назначить</button>
              </template>

              <template v-if="currentUser?.role === 'Executor' && item.assigneeUserId === currentUser.id">
                <button v-if="item.status === 'New'" @click="change(item, 'InProgress')">Взять в работу</button>
                <button v-if="item.status === 'InProgress'" @click="change(item, 'Closed')">Выполнена</button>
                <button v-if="item.status === 'InProgress'" @click="change(item, 'Cancelled')">Отменить</button>
              </template>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-else>
      <p>{{ errorText }}</p>
      <button @click="load">Повторить</button>
    </div>
  </main>
</template>

<style scoped>
table { border-collapse: collapse; width: 100%; font-size: 14px; }
th, td { border: 1px solid #ccc; padding: 7px; text-align: left; }
button, select { margin: 2px; padding: 5px; }
</style>