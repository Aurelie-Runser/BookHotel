import { createRouter, createWebHistory } from 'vue-router'

import NotFound from '@/application/views/NotFound.vue'
import HomeView from '@/application/views/HomeView.vue'

import RoomList from '@/application/views/rooms/RoomList.vue'
import RoomDetail from '@/application/views/rooms/RoomDetail.vue'
import RoomSearch from '@/application/views/rooms/RoomSearch.vue'
import RoomUserDetail from '@/application/views/rooms/RoomUserDetail.vue'
import ExtraList from '@/application/views/extras/ExtraList.vue'

import ProfilView from '@/application/views/user/ProfilView.vue'
import RegisterView from '@/application/views/user/RegisterView.vue'
import LoginView from '@/application/views/user/LoginView.vue'

import UsersView from '@/application/views/admin/UsersView.vue'
import AdminLayout from '@/application/views/admin/AdminLayout.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView
    },

    {
      path: '/rooms',
      name: 'rooms',
      component: RoomSearch,
    },

    {
      path: '/rooms/:id',
      name: 'room-detail-user',
      component: RoomUserDetail,
    },

    {
      path: '/register',
      name: 'register',
      component: RegisterView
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

    {
      path: '/admin',
      component: AdminLayout,
      meta: { requiresAuth: true },
      children: [
        {
          path: 'rooms',
          name: 'admin-rooms',
          component: RoomList,
        },
        {
          path: 'rooms/:id',
          name: 'admin-room-edit',
          component: RoomDetail,
        },
        {
          path: 'extras',
          name: 'admin-extras',
          component: ExtraList,
        },
        {
          path: 'users',
          name: 'admin-users',
          component: UsersView,
        },
      ],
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
