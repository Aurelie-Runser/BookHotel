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
  <main>
    <h1 class="title">Inscription</h1>

    <UserForm
      v-model="RegisterRequest"
      submitText="M'inscrire"
      :loading="loading"
      @submit="submitForm"
    />

    <RouterLink to="/login" class="inline-block mt-2 text-sm text-blue-600 hover:underline">
      J'ai déjà un compte
    </RouterLink>

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />

  </main>
</template>
