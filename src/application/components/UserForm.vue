<script setup lang="ts">
import { ref, defineProps, defineEmits, watch } from 'vue'
import LoadIcon from '@/application/components/icons/LoadIcon.vue'
import MessageComp from '@/application/components/MessageComp.vue'
import type { UserCreateDto, UserUpdateDto } from '@/domain/models/userModels'

interface Props {
  modelValue: UserCreateDto | UserUpdateDto
  submitText: string
  loading?: boolean
  errorMessage?: string
  successMessage?: string
}

const props = defineProps<Props>()
const emit = defineEmits<{
  (e: 'update:modelValue', value: UserCreateDto | UserUpdateDto): void
  (e: 'submit'): void
}>()

const localModel = ref({ ...props.modelValue })

watch(
  () => props.modelValue,
  (newValue) => {
    if (newValue) localModel.value = { ...newValue }
  },
  { immediate: true, deep: true }
)

watch(localModel, (val) => emit('update:modelValue', val), { deep: true })
</script>

<template>
  <form @submit.prevent="$emit('submit')" class="flex flex-col w-80 mx-auto gap-4">
    <div class="flex flex-col">
      <label class="mb-1 font-medium">Prénom</label>
      <input type="text" v-model="localModel.userFirstname" required minlength="2" maxlength="20" class="border rounded-md p-2"/>
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Nom de famille</label>
      <input type="text" v-model="localModel.userLastname" required minlength="2" maxlength="20" class="border rounded-md p-2"/>
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Email</label>
      <input type="email" v-model="localModel.userEmail" required class="border rounded-md p-2"/>
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Mot de passe</label>
      <input type="password" v-model="localModel.userPassword" minlength="3" maxlength="20" class="border rounded-md p-2"/>
    </div>

    <button v-if="!props.loading" type="submit" class="p-3 bg-blue-500 text-white rounded-md hover:bg-blue-600 transition">
      {{ props.submitText }}
    </button>

    <LoadIcon v-else />

    <div v-if="props.errorMessage">
      <MessageComp :message="props.errorMessage" type="error"/>
    </div>

    <div v-else-if="props.successMessage">
      <MessageComp :message="props.successMessage" type="success"/>
    </div>
  </form>
</template>