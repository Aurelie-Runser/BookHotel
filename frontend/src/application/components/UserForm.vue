<script setup lang="ts">
import { computed } from 'vue'
import type { UserCreateDto, UserUpdateDto } from '@/domain/models/userModels'

interface Props {
  modelValue: UserCreateDto | UserUpdateDto
  submitText: string
  loading?: boolean
  showHeader?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  showHeader: true
})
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
  <form @submit.prevent="handleSubmit">
    <div :class="['bg-white rounded-lg shadow overflow-hidden', {'bg-transparent shadow-none': !props.showHeader}]">
      <div v-if="props.showHeader" class="px-4 py-3 border-b">
        <h1 class="text-sm font-semibold text-gray-900">Mon profil</h1>
        <p class="text-sm text-gray-500">Mettez à jour vos informations</p>
      </div>

      <div class="p-4 space-y-3">
        <div class="grid grid-cols-1 gap-3">
          <div>
            <label for="firstname" class="mb-1 block text-sm font-medium text-gray-700">Prénom</label>
            <input
              type="text"
              id="firstname"
              name="firstname"
              :autocomplete="props.showHeader ? 'off' : 'given-name'"
              v-model="localModel.userFirstname"
              required
              minlength="2"
              maxlength="20"
              class="text-sm"
            />
          </div>
          <div>
            <label for="lastname" class="mb-1 block text-sm font-medium text-gray-700">Nom de famille</label>
            <input
              type="text"
              id="lastname"
              name="lastname"
              :autocomplete="props.showHeader ? 'off' : 'family-name'"
              v-model="localModel.userLastname"
              required
              minlength="2"
              maxlength="20"
              class="text-sm"
            />
          </div>
          <div>
            <label for="email" class="mb-1 block text-sm font-medium text-gray-700">Email</label>
            <input
              type="email"
              id="email"
              name="email"
              :autocomplete="props.showHeader ? 'off' : 'email'"
              v-model="localModel.userEmail"
              required
              class="text-sm"
            />
          </div>
          <div>
            <label for="password" class="mb-1 block text-sm font-medium text-gray-700">Mot de passe</label>
            <input
              id="password"
              name="password"
              type="password"
              v-model="localModel.userPassword"
              minlength="12"
              maxlength="254"
              class="text-sm"
            />
            <p class="mt-1 block text-xs font-medium text-gray-500">
              Dois faire plus de 12 caractères et contenir au moins&nbsp;: 1 lettre, 1 chiffre, 1 caractère spécial.
            </p>
          </div>
        </div>
      </div>

      <div class="px-4 pb-3">
        <button type="submit" class="btn btn-neutral w-full text-sm py-2" :disabled="props.loading">
          {{ props.loading ? 'Enregistrement...' : props.submitText }}
        </button>
      </div>
    </div>
  </form>
</template>
