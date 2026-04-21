import { createRouter, createWebHistory } from "vue-router";

import { RolesEnum } from "@/application/composables/roleEnum";

import NotFound from "@/application/views/NotFound.vue";
import HomeView from "@/application/views/HomeView.vue";

import RoomList from "@/application/views/rooms/RoomList.vue";
import RoomDetail from "@/application/views/rooms/RoomDetail.vue";
import RoomSearch from "@/application/views/rooms/RoomSearch.vue";
import RoomUserDetail from "@/application/views/rooms/RoomUserDetail.vue";
import ExtraList from "@/application/views/extras/ExtraList.vue";

import BookingView from "@/application/views/bookings/BookingView.vue";

import ProfilView from "@/application/views/user/ProfilView.vue";
import RegisterView from "@/application/views/user/RegisterView.vue";
import LoginView from "@/application/views/user/LoginView.vue";

import BookingSuccess from "@/application/views/booking/BookingSuccess.vue";

import AdminLayout from "@/application/views/admin/AdminLayout.vue";
import UsersView from "@/application/views/admin/UsersView.vue";

import AnalysesLayout from "@/application/views/analyses/AnalysesLayout.vue";
import RevenuesView from "@/application/views/analyses/RevenuesView.vue";
import RoomBookedMonhtlyView from "@/application/views/analyses/RoomBookedMonhtlyView.vue";
import ExtrasSelctedMonthlyView from "@/application/views/analyses/ExtrasSelctedMonthlyView.vue";
import ExtrasBookedMonthlyView from "@/application/views/analyses/ExtrasBookedMonthlyView.vue";

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: "/",
      name: "home",
      component: HomeView,
    },

    {
      path: "/rooms",
      name: "rooms",
      component: RoomSearch,
    },

    {
      path: "/rooms/:id",
      name: "room-detail-user",
      component: RoomUserDetail,
    },

    {
      path: "/bookings/:id",
      name: "bookings-room",
      component: BookingView,
    },

    {
      path: "/register",
      name: "register",
      component: RegisterView,
    },

    {
      path: "/login",
      name: "login",
      component: LoginView,
    },

    {
      path: "/profil",
      name: "profil",
      component: ProfilView,
      meta: { requiresAuth: true },
    },

    {
      path: "/analyses",
      component: AnalysesLayout,
      meta: { requiresAuth: true, roles: [RolesEnum.Responsable, RolesEnum.Administrateur] },
      redirect: '/analyses/revenues-monthly',
      children: [
        {
          path: "revenues-monthly",
          name: "analyses-revenues-monthly",
          component: RevenuesView,
        },
        {
          path: "room-booked-monhtly",
          name: "analyses-room-booked-monhtly",
          component: RoomBookedMonhtlyView,
        },
        {
          path: "extras-selected-monthly",
          name: "analyses-extras-selected-monthly",
          component: ExtrasSelctedMonthlyView,
        },
        {
          path: "extras-booked-monthly",
          name: "analyses-extras-booked-monthly",
          component: ExtrasBookedMonthlyView,
        },
      ]
    },

    {
      path: "/admin",
      component: AdminLayout,
      meta: { requiresAuth: true },
      redirect: '/admin/rooms',
      children: [
        {
          path: "rooms",
          name: "admin-rooms",
          component: RoomList,
          meta: { roles: [RolesEnum.Responsable, RolesEnum.Administrateur] },
        },
        {
          path: "rooms/:id",
          name: "admin-room-edit",
          component: RoomDetail,
          meta: { roles: [RolesEnum.Responsable, RolesEnum.Administrateur] },
        },
        {
          path: "extras",
          name: "admin-extras",
          component: ExtraList,
          meta: { roles: [RolesEnum.Responsable, RolesEnum.Administrateur] },
        },
        {
          path: "users",
          name: "admin-users",
          component: UsersView,
          meta: { roles: [RolesEnum.Administrateur] },
        },
      ],
    },

    {
      path: "/booking/success",
      name: "booking-success",
      component: BookingSuccess,
      meta: { requiresAuth: true },
    },

    { path: "/:pathMatch(.*)*", component: NotFound },
  ],
});

router.beforeEach((to, from, next) => {
  const isAuthenticated = document.cookie.split('; ').some(c => c.startsWith('token='));
  const userRole = localStorage.getItem("role");

  if (to.meta.requiresAuth && !isAuthenticated) {
    // pas connecté
    next("/login");
  } else if (to.meta.roles) {
    // route protégée par rôle
    if (to.meta.roles && Array.isArray(to.meta.roles)) {
      if (userRole && (to.meta.roles as string[]).includes(userRole)) {
        next();
      } else {
        next("/profil");
      }
    }
  } else {
    // route public
    next();
  }
});

export default router;
