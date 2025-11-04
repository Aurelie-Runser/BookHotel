import { createRouter, createWebHistory } from 'vue-router'

import NotFound from '@/application/views/NotFound.vue'
import HomeView from '@/application/views/HomeView.vue'

import RoomList from '@/application/views/rooms/RoomList.vue'

import ProfilView from '@/application/views/user/ProfilView.vue'
import RegisterView from '@/application/views/user/RegisterView.vue'
import LoginView from '@/application/views/user/LoginView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },

    {
      path: '/room',
      name: 'rooms-list',
      component: RoomList,
    },

    {
      path: '/register',
      name: 'register',
      component: RegisterView,
    },

    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },

    {
      path: '/profil',
      name: 'profil',
      component: ProfilView,
    },

    { path: '/:pathMatch(.*)*', component: NotFound },
  ],
})

export default router
