<script setup lang="ts">
import { ref } from 'vue';

const links = [
  { to: '/analyses/revenues-monthly', label: 'C.A Mensuel' },
  { to: '/analyses/room-booked-monhtly', label: 'Res. Chambres / Mensuel' },
  { to: '/analyses/extras-selected-monthly', label: 'Select. Extras / Mensuel' },
]

const isMenuDashboardOpen = ref<boolean>(false)

function openDashbordMenu() {
  isMenuDashboardOpen.value = !isMenuDashboardOpen.value
}

</script>

<template>
  <main class="content flex gap-5">
    <aside class="menu-dashbord"
      :class="isMenuDashboardOpen ? 'menu-dashboard--open' : 'menu-dashboard--close'">

      <button class="menu-dashbord-toggle" @click="openDashbordMenu()" :aria-label="(isMenuDashboardOpen ? 'fermer' : 'ouvrir' ) + ' le menu du dashboard'">
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
          <path fill-rule="evenodd" d="M12 2.25c-5.385 0-9.75 4.365-9.75 9.75s4.365 9.75 9.75 9.75 9.75-4.365 9.75-9.75S17.385 2.25 12 2.25Zm.53 5.47a.75.75 0 0 0-1.06 0l-3 3a.75.75 0 1 0 1.06 1.06l1.72-1.72v5.69a.75.75 0 0 0 1.5 0v-5.69l1.72 1.72a.75.75 0 1 0 1.06-1.06l-3-3Z" clip-rule="evenodd" />
        </svg>

        <span>
          Menu Dashborad
        </span>
      </button>

      <nav>
        <ul>
          <li v-for="link in links" :key="link.label">
            <RouterLink :to="link.to" @click="openDashbordMenu()"
              class="btn btn-invert py-4 border-0 my-2 text-start"
              active-class="btn-nav-active">
              {{ link.label }}
            </RouterLink>
          </li>
        </ul>
      </nav>
    </aside>

    <RouterView />
  </main>
</template>