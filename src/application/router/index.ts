import { createRouter, createWebHistory } from 'vue-router'

import NotFound from '@/application/views/NotFound.vue'
import HomeView from '@/application/views/HomeView.vue'

import RoomList from '@/application/views/rooms/RoomList.vue'
import ExtraList from '@/application/views/extras/ExtraList.vue'

import ProfilView from '@/application/views/user/ProfilView.vue'
import RegisterView from '@/application/views/user/RegisterView.vue'
import LoginView from '@/application/views/user/LoginView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView
    },

    {
      path: '/room',
      name: 'rooms-list',
      component: RoomList
    },

    {
      path: '/register',
      name: 'register',
      component: RegisterView
    },

    {
      path: '/extras',
      name: 'extras',
      component: ExtraList,
    },

    {
      path: '/login',
      name: 'login',
      component: LoginView
    },

    {
      path: '/profil',
      name: 'profil',
      component: ProfilView,
      meta: { requiresAuth: true }
    },

    { path: '/:pathMatch(.*)*', component: NotFound },
  ],
})

router.beforeEach((to, from, next) => {
  const isAuthenticated = !!localStorage.getItem('token')

  if (to.meta.requiresAuth && !isAuthenticated) {
    next('/login')
  } else {
    next()
  }
})

export default router
