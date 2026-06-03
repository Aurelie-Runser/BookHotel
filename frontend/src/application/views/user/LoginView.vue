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
  <main id="main" class="min-h-[calc(100vh-6rem)] flex items-center justify-center px-4 py-8">
    <div class="w-full max-w-md">
      <div class="bg-white/90 backdrop-blur rounded-2xl shadow-xl border border-white/60 overflow-hidden">
        <div class="px-6 pt-6 pb-4 border-b border-gray-100">
          <p class="text-sm font-semibold uppercase tracking-[0.2em] text-blue-600 mb-2">Connexion</p>
          <h1 class="text-2xl font-bold text-gray-900">Ravi de vous revoir</h1>
          <p class="text-sm text-gray-500 mt-1">Connectez-vous pour gérer vos réservations et votre profil.</p>
        </div>

        <form @submit.prevent="submitForm" class="px-6 pt-6 pb-4 space-y-4">
          <div class="space-y-1.5">
            <label for="Email" class="text-sm font-medium text-gray-700">Email</label>
            <div class="relative">
              <span class="absolute inset-y-0 left-3 flex items-center text-gray-400 text-sm">@</span>
              <input
                id="Email"
                name="Email"
                v-model="loginRequest.email"
                type="email"
                required
                class="w-full pl-8 pr-3 py-2 rounded-lg border border-gray-200 bg-gray-50/60 text-sm text-gray-900 placeholder:text-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition"
                placeholder="vous@example.com"
              />
            </div>
          </div>

          <div class="space-y-1.5">
            <label for="Password" class="text-sm font-medium text-gray-700">Mot de passe</label>
            <div class="relative">
              <span class="absolute inset-y-0 left-3 flex items-center text-gray-400 text-sm">•••</span>
              <input
                id="Password"
                name="Password"
                v-model="loginRequest.password"
                type="password"
                minlength="3"
                maxlength="20"
                required
                class="w-full pl-10 pr-3 py-2 rounded-lg border border-gray-200 bg-gray-50/60 text-sm text-gray-900 placeholder:text-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition"
                placeholder="Votre mot de passe"
              />
            </div>
          </div>

          <button
            type="submit"
            class="w-full inline-flex items-center justify-center gap-2 rounded-lg bg-blue-600 text-white text-sm font-semibold py-2.5 mt-1 shadow-sm hover:bg-blue-700 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2 focus-visible:ring-blue-600 disabled:bg-blue-300 disabled:cursor-not-allowed transition"
            :disabled="loading"
          >
            <svg
              v-if="loading"
              xmlns="http://www.w3.org/2000/svg"
              width="20"
              height="20"
              viewBox="0 0 24 24"
              class="animate-spin"
            >
              <path
                fill="currentColor"
                opacity=".25"
                d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
              />
              <path
                fill="currentColor"
                d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z"
              />
            </svg>
            <span>{{ loading ? 'Connexion...' : 'Je me connecte' }}</span>
          </button>
        </form>

        <div class="px-6 pb-5 border-t border-gray-100 bg-gray-50/80">
          <p class="text-sm text-gray-600">
            Pas encore de compte ?
            <RouterLink to="/register" class="font-medium text-blue-600 hover:text-blue-700 hover:underline">
              Créer un compte
            </RouterLink>
          </p>
        </div>
      </div>

      <ToastComp
        :show="showToast"
        :message="toastMessage"
        :type="toastType"
        @close="showToast = false"
      />
    </div>
  </main>
</template>
