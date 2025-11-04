<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { type UserDto } from '@/domain/models/userModels'
import { GetProfil } from '@/domain/services/userService'
import MessageComp from '@/application/components/MessageComp.vue'

const user = ref<UserDto>()
const logError = ref<string>('')

onMounted(async () => {
  logError.value = ''

  try {
    const response = await GetProfil()
    user.value = response
  } catch (error: any) {
    logError.value = error?.message || 'Échec de la récupération de votre profil.'
  }
})
</script>

<template>
  <main class="flex flex-col items-center mt-10">
    <h1 class="text-2xl font-semibold mb-6">Profil</h1>

    <div v-if="logError.length > 0">
      <MessageComp :message="logError" type="error" />
    </div>

    <pre>{{ user }}</pre>
    
  </main>
</template>
