<script setup lang="ts">
import UsersTable from "@/application/components/UsersTable.vue";
</script>

<template>
  <main class="min-h-[calc(100vh-4rem)] bg-slate-50/60">
    <div class="max-w-7xl mx-auto px-4 py-6 space-y-4">
      <div class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-5 py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
        <div>
          <p class="text-[11px] font-semibold tracking-[0.3em] uppercase text-blue-600 mb-1">Administration</p>
          <h1 class="text-2xl sm:text-3xl font-bold text-gray-900">Gestion des rôles</h1>
          <p class="text-xs sm:text-sm text-gray-500 mt-1">
            Assignez les rôles aux utilisateurs pour contrôler l’accès à l’administration.
          </p>
        </div>
      </div>

      <UsersTable />
    </div>
  </main>
</template>
