<script setup lang="ts">
const props = defineProps<{
  show: boolean
  message: string
  type?: 'success' | 'error'
}>()

const emit = defineEmits(['close'])
</script>

<template>
  <Transition
    enter-active-class="transition duration-300 ease-out"
    enter-from-class="translate-y-2 opacity-0"
    enter-to-class="translate-y-0 opacity-100"
    leave-active-class="transition duration-200 ease-in"
    leave-from-class="translate-y-0 opacity-100"
    leave-to-class="translate-y-2 opacity-0"
  >
    <div
      v-if="show"
      class="fixed bottom-4 right-4 px-6 py-3 rounded-lg shadow-lg flex items-center gap-3 z-50"
      :class="type === 'success' ? 'bg-green-600 text-white' : 'bg-red-600 text-white'"
      :role="type === 'error' ? 'alert' : 'status'"
      :aria-live="type === 'error' ? 'assertive' : 'polite'"
      aria-atomic="true"
    >
      <span class="text-xl" aria-hidden="true">
        {{ type === 'success' ? '✓' : '✕' }}
      </span>
      <span>{{ message }}</span>
    </div>
  </Transition>
</template>