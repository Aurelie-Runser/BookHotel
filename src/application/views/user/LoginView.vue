<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import type { UserLoginDto } from '@/domain/models/userModels'
import { GetUserLogin } from '@/domain/services/userService'
import ToastComp from '@/application/components/ToastComp.vue'

const router = useRouter()

const loginRequest = ref<UserLoginDto>({
  email: '',
  password: '',
})

const loading = ref<boolean>(false)

const submitForm = async () => {
  loading.value = true

  try {
    await GetUserLogin(loginRequest.value)
    router.push('/profil')
  } catch (err: any) {
    showToastMessage('Échec de la connexion. Vérifiez vos identifiants.', 'error')
  }

  loading.value = false
}

const showToast = ref(false)
const toastMessage = ref('')
const toastType = ref<'success' | 'error'>('success')

const showToastMessage = (message: string, type: 'success' | 'error') => {
  toastMessage.value = message
  toastType.value = type
  showToast.value = true
  setTimeout(() => {
    showToast.value = false
  }, 3000)
}
</script>

<template>
  <main>
    <h1 class="title">Connexion</h1>

    <form
      @submit.prevent="submitForm"
      class="flex flex-col w-80 gap-2"
    >
      <div class="flex flex-col">
        <label for="Email" class="mb-1 font-medium">Email</label>
        <input
          type="email"
          id="Email"
          v-model="loginRequest.email"
          required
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
        />
      </div>

      <button
        type="submit"
        class="btn btn-neutral py-4 mt-2"
        :disabled="loading"
      >
        {{ loading ? 'Connexion...' : 'Je me connecte' }}
      </button>

      <RouterLink to="/register" class="inline-block mt-2 text-sm text-blue-600 hover:underline">
        Je n'ai pas de compte
      </RouterLink>

      <ToastComp
        :show="showToast"
        :message="toastMessage"
        :type="toastType"
        @close="showToast = false"
      />
    </form>
  </main>
</template>
