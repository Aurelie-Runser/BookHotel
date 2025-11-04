<script setup lang="ts">
import { computed, defineProps, defineEmits } from 'vue'
import type { UserCreateDto, UserUpdateDto } from '@/domain/models/userModels'

interface Props {
  modelValue: UserCreateDto | UserUpdateDto
  submitText: string
  loading?: boolean
}

const props = defineProps<Props>()
const emit = defineEmits<{
  (e: 'update:modelValue', value: UserCreateDto | UserUpdateDto): void
  (e: 'submit'): void
}>()

const localModel = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const handleSubmit = async () => {
  emit('submit')
}
</script>

<template>
  <form @submit.prevent="handleSubmit" class="flex flex-col w-80 gap-2">
    <div class="flex flex-col">
      <label class="mb-1 font-medium">Prénom</label>
      <input
        type="text"
        v-model="localModel.userFirstname"
        required
        minlength="2"
        maxlength="20"
      />
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Nom de famille</label>
      <input
        type="text"
        v-model="localModel.userLastname"
        required
        minlength="2"
        maxlength="20"
      />
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Email</label>
      <input type="email" v-model="localModel.userEmail" required />
    </div>

    <div class="flex flex-col">
      <label class="mb-1 font-medium">Mot de passe</label>
      <input
        type="password"
        v-model="localModel.userPassword"
        minlength="3"
        maxlength="20"
      />
    </div>

    <button type="submit" class="btn btn-neutral py-4 mt-2" :disabled="props.loading">
      {{ props.loading ? 'Enregistrement...' : props.submitText }}
    </button>
  </form>
</template>
