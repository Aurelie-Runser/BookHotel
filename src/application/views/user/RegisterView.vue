<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import type { UserCreateDto } from '@/domain/models/userModels'
import { AddUser } from '@/domain/services/userService'
import LoadIcon from '@/application/components/icons/LoadIcon.vue'
import MessageComp from '@/application/components/MessageComp.vue'

const router = useRouter()

const RegisterRequest = ref<UserCreateDto>({
  userLastname: '',
  userFirstname: '',
  userEmail: '',
  userPassword: ''
})

const loading = ref<boolean>(false)
const logError = ref<string>('')

const submitForm = async () => {
  logError.value = ''
  loading.value = true

  try {
    await AddUser(RegisterRequest.value)
    router.push('/profil')
  } catch (err: any) {
    logError.value = err?.message || 'Échec de l\'inscription.'
  }

  loading.value = false
}
</script>

<template>
  <main class="flex flex-col items-center mt-10">
    <h1 class="text-2xl font-semibold mb-6">Inscription</h1>

      <form
        @submit.prevent="submitForm"
        class="flex flex-col w-80 mx-auto gap-4"
      >
        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Prénom</label>
          <input
            type="text"
            id="userFirstname"
            v-model="RegisterRequest.userFirstname"
            required
            minlength="2"
            maxlength="20"
            class="border rounded-md p-2"
          />
        </div>
        
        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Nom de famille</label>
          <input
            type="text"
            id="userLastname"
            v-model="RegisterRequest.userLastname"
            required
            minlength="2"
            maxlength="20"
            class="border rounded-md p-2"
          />
        </div>

        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Email</label>
          <input
            type="email"
            id="userEmail"
            v-model="RegisterRequest.userEmail"
            required
            class="border rounded-md p-2"
          />
        </div>

        <div class="flex flex-col">
          <label for="Password" class="mb-1 font-medium">Mot de passe</label>
          <input
            type="password"
            id="userPassword"
            v-model="RegisterRequest.userPassword"
            minlength="3"
            maxlength="20"
            required
            class="border rounded-md p-2"
          />
        </div>

        <button
          v-if="!loading"
          type="submit"
          class="p-3 bg-blue-500 text-white rounded-md hover:bg-blue-600 transition"
        >
          M'inscrire
        </button>

        <LoadIcon v-else />

        <div v-if="logError.length > 0">
          <MessageComp :message="logError" type="error" />
        </div>
      </form>

      <RouterLink to="/login" class="text-sm text-blue-600 hover:underline">
        J'ai déjà un compte
      </RouterLink>

  </main>
</template>
