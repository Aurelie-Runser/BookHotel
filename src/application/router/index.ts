import { createRouter, createWebHistory } from 'vue-router'

import NotFound from '@/application/views/NotFound.vue'
import HomeView from '@/application/views/HomeView.vue'

import RoomList from '@/application/views/rooms/RoomList.vue'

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

    { path: '/:pathMatch(.*)*', component: NotFound },
  ],
})

export default router
