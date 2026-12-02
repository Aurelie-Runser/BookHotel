<script setup lang="ts">
import { onMounted, onUnmounted, ref } from "vue";
import { RolesEnum } from "@/application/composables/roleEnum";
import { useAuth } from "@/application/composables/useAuth.ts";
const { isLogin, userRole, updateLoginStatus } = useAuth();

const isMobileOpen = ref(false);

// Écoute les changements de localStorage (par ex. déconnexion dans un autre onglet)
onMounted(() => {
  window.addEventListener("storage", updateLoginStatus);
});

onUnmounted(() => {
  window.removeEventListener("storage", updateLoginStatus);
});
</script>

<template>
  <header class="sticky z-50 top-4 px-4">

    <a href="#main" class="sr-only focus:not-sr-only focus:absolute focus:top-2 focus:left-2 focus:bg-white focus:p-2 focus:z-50">Aller au contenu</a>
    
    <div
      class="max-w-7xl mx-auto bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-lg shadow-blue-950/5 px-4 sm:px-6 py-3 flex items-center gap-4"
    >
      <RouterLink
        to="/"
        class="flex items-center gap-2 mr-auto"
      >
        <div class="h-9 w-9 rounded-xl bg-blue-600 flex items-center justify-center shadow-md shadow-blue-500/40 shrink-0">
          <span class="text-white text-lg">BH</span>
        </div>
        <div class="hidden sm:flex flex-col leading-tight">
          <span class="text-sm font-semibold text-gray-900">BookHotel</span>
          <span class="text-xs text-gray-500">Réservez à Strasbourg</span>
        </div>
      </RouterLink>

      <button
        type="button"
        class="inline-flex items-center justify-center rounded-full border border-gray-200 bg-white/70 p-1.5 text-gray-600 hover:bg-gray-100 hover:text-gray-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-blue-600 focus-visible:ring-offset-2 md:hidden"
        @click="isMobileOpen = !isMobileOpen"
        :aria-expanded="isMobileOpen ? 'true' : 'false'"
      >
        <span class="sr-only">Menu</span>
        <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24">
          <path fill="currentColor" d="M3 7h18v2H3zm0 5h18v2H3zm0 5h18v2H3z" />
        </svg>
      </button>

      <nav aria-label="Menu Principal" class="hidden md:flex items-center gap-4 text-sm">
        <RouterLink to="/rooms" active-class="nav-active" class="border border-green-500 px-4 py-2 rounded-md text-sm text-center text-green-700 hover:text-green-700">
          Nos Chambres
        </RouterLink>

        <template v-if="!isLogin">
          <RouterLink to="/login" class="btn btn-neutral text-sm" active-class="btn-nav-active">
            Connexion
          </RouterLink>
          <RouterLink to="/register" class="btn btn-invert text-sm" active-class="btn-nav-active">
            Inscription
          </RouterLink>
        </template>

        <template v-else>
          <template v-if="userRole === RolesEnum.Responsable || userRole === RolesEnum.Administrateur">
            <RouterLink to="/analyses" class="btn btn-invert text-sm" active-class="btn-nav-active">
              Dashboard Analyses
            </RouterLink>
            <RouterLink to="/admin/rooms" class="btn btn-invert text-sm" active-class="btn-nav-active">
              Gérer Chambres
            </RouterLink>
            <RouterLink to="/admin/extras" class="btn btn-invert text-sm" active-class="btn-nav-active">
              Gérer Extras
            </RouterLink>
          </template>

          <template v-if="userRole === RolesEnum.Administrateur">
            <RouterLink to="/admin/users" class="btn btn-invert text-sm" active-class="btn-nav-active">
              Gérer les Rôles
            </RouterLink>
          </template>

          <RouterLink to="/profil" class="btn btn-neutral text-sm" active-class="btn-nav-active">
            Mon Compte
          </RouterLink>
        </template>
      </nav>

      <div v-if="isMobileOpen" class="w-full fixed top-14 p-2 left-0 bg-white md:hidden mt-3 z-50 shadow-lg shadow-blue-950/5 rounded-md">
        <nav aria-label="Menu Principal" class="grid grid-cols-2 gap-2">
          <RouterLink
            to="/rooms"
            active-class="nav-active"
            class="w-full text-center border border-green-500 px-4 py-2 rounded-md text-sm text-green-700 hover:text-green-700 hover:bg-green-50"
            @click="isMobileOpen = false"
          >
            Nos Chambres
          </RouterLink>

          <template v-if="!isLogin">
            <RouterLink
              to="/login"
              class="btn btn-neutral text-sm w-full text-center"
              active-class="btn-nav-active"
              @click="isMobileOpen = false"
            >
              Connexion
            </RouterLink>
            <RouterLink
              to="/register"
              class="btn btn-invert text-sm w-full text-center"
              active-class="btn-nav-active"
              @click="isMobileOpen = false"
            >
              Inscription
            </RouterLink>
          </template>

          <template v-else>
            <template v-if="userRole === RolesEnum.Responsable || userRole === RolesEnum.Administrateur">
              <RouterLink
                to="/analyses"
                class="btn btn-invert text-sm w-full text-center"
                active-class="btn-nav-active"
                @click="isMobileOpen = false"
              >
                Dashboard Analyses
              </RouterLink>
              <RouterLink
                to="/admin/rooms"
                class="btn btn-invert text-sm w-full text-center"
                active-class="btn-nav-active"
                @click="isMobileOpen = false"
              >
                Gérer Chambres
              </RouterLink>
              <RouterLink
                to="/admin/extras"
                class="btn btn-invert text-sm w-full text-center"
                active-class="btn-nav-active"
                @click="isMobileOpen = false"
              >
                Gérer Extras
              </RouterLink>
            </template>

            <template v-if="userRole === RolesEnum.Administrateur">
              <RouterLink
                to="/admin/users"
                class="btn btn-invert text-sm w-full text-center"
                active-class="btn-nav-active"
                @click="isMobileOpen = false"
              >
                Gérer les Rôles
              </RouterLink>
            </template>

            <RouterLink
              to="/profil"
              class="btn btn-neutral text-sm w-full text-center"
              active-class="btn-nav-active"
              @click="isMobileOpen = false"
            >
              Mon Compte
            </RouterLink>
          </template>
        </nav>
      </div>
    </div>
  </header>
</template>
