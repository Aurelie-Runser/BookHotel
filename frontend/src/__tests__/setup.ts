import { afterAll } from 'vitest'
import { createRouter, createMemoryHistory } from 'vue-router'

export const router = createRouter({
  history: createMemoryHistory(), // ✅ Utilisation de createMemoryHistory pour éviter les blocages
  routes: [
    { path: '/', component: { template: '<div />' } },
  ]
})

afterAll(() => {
  // Vitest se charge déjà de nettoyer après chaque test
})
