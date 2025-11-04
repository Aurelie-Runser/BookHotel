<script setup lang="ts">
import { computed } from 'vue'

interface Props {
  message: string
  type?: 'success' | 'error' | 'info'
}

const props = defineProps<Props>()

// Classe dynamique selon le type du message
const messageClass = computed(() => {
  switch (props.type) {
    case 'success':
      return 'bg-green-100 text-green-800 border-green-400'
    case 'error':
      return 'bg-red-100 text-red-800 border-red-400'
    case 'info':
      return 'bg-blue-100 text-blue-800 border-blue-400'
    default:
      return 'bg-gray-100 text-gray-800 border-gray-300'
  }
})
</script>

<template>
  <div
    v-if="message"
    :class="`border p-3 rounded-lg text-center font-medium shadow-sm ${messageClass}`"
  >
    {{ message }}
  </div>
</template>
