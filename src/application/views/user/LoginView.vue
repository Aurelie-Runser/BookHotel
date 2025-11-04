<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import type { UserLoginDto } from '@/domain/models/userModels'
import { GetUserLogin } from '@/domain/services/userService'
import LoadIcon from '@/application/components/icons/LoadIcon.vue'
import MessageComp from '@/application/components/MessageComp.vue'

const router = useRouter()

const loginRequest = ref<UserLoginDto>({
  email: '',
  password: '',
})

const loading = ref<boolean>(false)
const logError = ref<string>('')

const submitForm = async () => {
  logError.value = ''
  loading.value = true

  try {
    await GetUserLogin(loginRequest.value)
    router.push('/profil')
  } catch (err: any) {
    logError.value = err?.message || 'Échec de la connexion. Vérifiez vos identifiants.'
  }

  loading.value = false
}
</script>

<template>
  <main class="flex flex-col items-center mt-10">
    <h1 class="text-2xl font-semibold mb-6">Connexion</h1>

    <form
      @submit.prevent="submitForm"
      class="flex flex-col w-80 mx-auto gap-4"
    >
      <div class="flex flex-col">
        <label for="Email" class="mb-1 font-medium">Email</label>
        <input
          type="email"
          id="Email"
          v-model="loginRequest.email"
          required
          class="border rounded-md p-2"
        />
      </div>

      <div class="flex flex-col">
        <label for="Password" class="mb-1 font-medium">Mot de passe</label>
        <input
          type="password"
          id="Password"
          v-model="loginRequest.password"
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
        Me connecter
      </button>

      <LoadIcon v-else />

      <RouterLink to="/register" class="text-sm text-blue-600 hover:underline">
        Je n'ai pas de compte
      </RouterLink>

      <div v-if="logError.length > 0">
        <MessageComp :message="logError" type="error" />
      </div>
    </form>
  </main>
</template>
