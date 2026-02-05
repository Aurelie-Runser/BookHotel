<script setup lang="ts">
const links = [
  { to: '/analyses/revenues-monthly', label: 'C.A Mensuel' },
  { to: '/analyses/room-booked-monhtly', label: 'Res. Chambres / Mensuel' },
  { to: '/analyses/extras-selected-monthly', label: 'Select. Extras / Mensuel' },
]
</script>

<template>
  <main class="content flex gap-5">
    <aside class="flex-none sticky top-28 w-fit max-w-2xs h-[80vh] p-2 bg-blue-50 rounded-lg shadow overflow-hidden">
      <nav>
        <ul>  
          <li v-for="link in links" :key="link.label">
            <RouterLink :to="link.to"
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