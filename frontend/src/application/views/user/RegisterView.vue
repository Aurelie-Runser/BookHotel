<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import type { UserCreateDto } from '@/domain/models/userModels'
import { AddUser } from '@/domain/services/userService'
import UserForm from "@/application/components/UserForm.vue";
import ToastComp from "@/application/components/ToastComp.vue";

const router = useRouter()

const RegisterRequest = ref<UserCreateDto>({
  userLastname: '',
  userFirstname: '',
  userEmail: '',
  userPassword: ''
})

const loading = ref<boolean>(false)

const submitForm = async () => {
  loading.value = true

  try {
    await AddUser(RegisterRequest.value)
    router.push('/profil')
  } catch (err: any) {
    showToastMessage('Échec de l\'inscription.', 'error')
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
          <p class="text-sm font-semibold uppercase tracking-[0.2em] text-blue-600 mb-2">Inscription</p>
          <h1 class="text-2xl font-bold text-gray-900">Créez votre compte</h1>
          <p class="text-sm text-gray-500 mt-1">Gérez vos réservations en quelques clics.</p>
        </div>

        <div class="pb-4">
          <UserForm
            v-model="RegisterRequest"
            submitText="M'inscrire"
            :loading="loading"
            :showHeader="false"
            @submit="submitForm"
          />
        </div>

        <div class="px-6 pb-5 border-t border-gray-100 bg-gray-50/80">
          <p class="text-sm text-gray-600">
            Vous avez déjà un compte ?
            <RouterLink to="/login" class="font-medium text-blue-600 hover:text-blue-700 hover:underline">
              Se connecter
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
