<script setup lang="ts">
import { onMounted, onUnmounted, ref } from "vue";
import { RolesEnum } from "@/application/composables/roleEnum";
import { useAuth } from "@/application/composables/useAuth.ts";
const { isLogin, userRole, updateLoginStatus } = useAuth();

// Écoute les changements de localStorage (par ex. déconnexion dans un autre onglet)
onMounted(() => {
  window.addEventListener("storage", updateLoginStatus);
});

onUnmounted(() => {
  window.removeEventListener("storage", updateLoginStatus);
});
</script>

<template>
  <header class="sticky z-50 top-4 p-4 max-w-7xl mx-auto bg-blue-50 rounded-lg shadow mt-4">
    <nav>
      <ul class="flex flex-wrap gap-3 items-center justify-end">
        <li>
          <RouterLink to="/">Accueil</RouterLink>
        </li>
        <li class="mr-auto">
          <RouterLink to="/rooms">Les Chambres</RouterLink>
        </li>

        <template v-if="!isLogin">
          <li>
            <RouterLink to="/login" class="btn btn-neutral">Connexion</RouterLink>
          </li>
          <li>
            <RouterLink to="/register" class="btn btn-invert">Inscription</RouterLink>
          </li>
        </template>

        <template v-else>

          <template v-if="userRole === RolesEnum.Responsable
                      ||  userRole === RolesEnum.Administrateur"
          >
            <li>
              <RouterLink to="/admin/rooms" class="btn btn-invert">Gérer Chambres</RouterLink>
            </li>
            <li>
              <RouterLink to="/admin/extras" class="btn btn-invert">Gérer Extras</RouterLink>
            </li>
            <li>
              <RouterLink to="/analyses/revenue-monthly" class="btn btn-invert">Vue CA</RouterLink>
            </li>
            <li>
              <RouterLink to="/analyses/when-booking" class="btn btn-invert">Quand ?</RouterLink>
            </li>
          </template>

          <template v-if="userRole === RolesEnum.Administrateur">
            <li>
              <RouterLink to="/admin/users" class="btn btn-invert">Gérer les Rôles</RouterLink>
            </li>
          </template>

          <li>
            <RouterLink to="/profil" class="btn btn-neutral">Mon Compte</RouterLink>
          </li>
        </template>
      </ul>
    </nav>
  </header>
</template>