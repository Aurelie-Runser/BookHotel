<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import type { UserCreateDto } from '@/domain/models/userModels'
import { AddUser } from '@/domain/services/userService'
import UserForm from "@/application/components/UserForm.vue";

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

      <UserForm
        v-model="RegisterRequest"
        submitText="M'inscrire"
        :loading="loading"
        :errorMessage="logError"
        @submit="submitForm"
      />

      <RouterLink to="/login" class="text-sm text-blue-600 hover:underline">
        J'ai déjà un compte
      </RouterLink>

  </main>
</template>
