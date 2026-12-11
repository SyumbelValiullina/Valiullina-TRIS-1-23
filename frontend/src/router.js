import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'; import TicketNew from './pages/TicketNew.vue'; import Login from './pages/Login.vue'
import { currentUser } from './auth.js'
export const router=createRouter({history:createWebHistory(),routes:[{path:'/',component:TicketList,meta:{auth:true}},{path:'/new',component:TicketNew,meta:{auth:true,role:'Customer'}},{path:'/login',component:Login}]})
router.beforeEach(to=>{if(to.meta.auth&&!currentUser.value)return '/login';if(to.meta.role&&currentUser.value?.role!==to.meta.role)return '/';if(to.path==='/login'&&currentUser.value)return '/';return true})
