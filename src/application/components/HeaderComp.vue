<script setup lang="ts">
import { useRoute } from 'vue-router'
import { onMounted, onUnmounted, ref, watch } from "vue";
import { RolesEnum } from "@/application/composables/roleEnum";
import { useAuth } from "@/application/composables/useAuth.ts";
const { isLogin, userRole, updateLoginStatus } = useAuth();

const route = useRoute()

const isMenuOpen = ref<boolean>(false)

function toggleMenu() {
  isMenuOpen.value = !isMenuOpen.value
}

watch(route, () => {
  isMenuOpen.value = false
})

// Écoute les changements de localStorage (par ex. déconnexion dans un autre onglet)
onMounted(() => {
  window.addEventListener("storage", updateLoginStatus);
});

onUnmounted(() => {
  window.removeEventListener("storage", updateLoginStatus);
});
</script>

<template>
  <header class="fixed md:sticky z-40 top-0 md:top-4 left-0 right-0 px-6 block max-w-7xl mx-auto">

    <button v-if="!isMenuOpen" class="header-main-btn" aria-label="Ouvrir le menu" @click="toggleMenu()">
      <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.5" stroke="currentColor" class="size-6">
        <path stroke-linecap="round" stroke-linejoin="round" d="M3.75 6.75h16.5M3.75 12h16.5m-16.5 5.25h16.5" />
      </svg>
    </button>

    <button v-else class="header-main-btn" aria-label="Fermer le menu" @click="toggleMenu()">
      <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.5" stroke="currentColor" class="size-6">
        <path stroke-linecap="round" stroke-linejoin="round" d="M6 18 18 6M6 6l12 12" />
    </svg>
    </button>
    
    <nav class="header-main" :class="!isMenuOpen ? 'menu-close' : ''">
      <ul class="header-main--list">
        <li>
          <RouterLink to="/" active-class="nav-active">Accueil</RouterLink>
        </li>
        <li class="mb-auto md:mb-0 md:mr-auto">
          <RouterLink to="/rooms" active-class="nav-active">Les Chambres</RouterLink>
        </li>

        <template v-if="!isLogin">
          <li>
            <RouterLink to="/login" class="btn btn-neutral" active-class="btn-nav-active">Connexion</RouterLink>
          </li>
          <li>
            <RouterLink to="/register" class="btn btn-invert" active-class="btn-nav-active">Inscription</RouterLink>
          </li>
        </template>

        <template v-else>

          <template v-if="userRole === RolesEnum.Responsable
                      ||  userRole === RolesEnum.Administrateur"
          >
            <li>
              <RouterLink to="/analyses" class="btn btn-invert" active-class="btn-nav-active">Dashbord Analyses</RouterLink>
            </li>
            <li>
              <RouterLink to="/admin/rooms" class="btn btn-invert" active-class="btn-nav-active">Gérer Chambres</RouterLink>
            </li>
            <li>
              <RouterLink to="/admin/extras" class="btn btn-invert" active-class="btn-nav-active">Gérer Extras</RouterLink>
            </li>
          </template>

          <template v-if="userRole === RolesEnum.Administrateur">
            <li>
              <RouterLink to="/admin/users" class="btn btn-invert" active-class="btn-nav-active">Gérer les Rôles</RouterLink>
            </li>
          </template>

          <li>
            <RouterLink to="/profil" class="btn btn-neutral" active-class="btn-nav-active">Mon Compte</RouterLink>
          </li>
        </template>
      </ul>
    </nav>
  </header>
</template>