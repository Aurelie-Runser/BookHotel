<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import type { RoomForm } from '@/domain/models/roomModels';
import { roomService } from '@/domain/services/roomService';
import { extractErrorMessage, extractSuccessMessage } from '@/infrastructure/utils/errorHandler';
import { usePictureUpload } from '@/application/composables/usePictureUpload'

const router = useRouter();
const route = useRoute();

const isNew = computed(() => route.params.id === 'new');
const roomId = computed(() => isNew.value ? null : Number(route.params.id));

const loading = ref(false);
const saving = ref(false);
const showToast = ref(false);
const toastMessage = ref('');
const toastType = ref<'success' | 'error'>('success');

const { pictureFile, pictureSrc, pictureByte, errorPicture, handlePictureChange, removePicture } = usePictureUpload()

const form = ref({
  roomName: '',
  roomDescription: '',
  roomPicture: undefined,
  roomPrice: 0,
  roomCapacity: 1,
  roomStar: 3,
  roomIsOpen: true
} as RoomForm);

const errors = ref({
  roomName: '',
  roomDescription: '',
  roomPicture: '',
  roomPrice: '',
  roomCapacity: '',
  roomStar: ''
});

const nameCharCount = computed(() => form.value.roomName.length);
const descCharCount = computed(() => form.value.roomDescription.length);

const isFormValid = computed(() => {
  return (
    form.value.roomName.length >= 3 &&
    form.value.roomName.length <= 20 &&
    form.value.roomDescription.length >= 5 &&
    form.value.roomDescription.length <= 100 &&
    form.value.roomPrice > 0 &&
    form.value.roomCapacity >= 1 &&
    form.value.roomCapacity <= 20 &&
    form.value.roomStar >= 1 &&
    form.value.roomStar <= 5 &&
    errorPicture.value == ''
  );
});

const loadRoom = async () => {
  if (isNew.value || !roomId.value) return;

  loading.value = true;
  try {
    const room = await roomService.getById(roomId.value, true);
    form.value = {
      roomName: room.roomName,
      roomDescription: room.roomDescription,
      roomPicture: undefined,
      roomPrice: room.roomPrice,
      roomCapacity: room.roomCapacity,
      roomStar: room.roomStar,
      roomIsOpen: room.roomIsOpen ?? true
    };
    pictureSrc.value = room.roomPictureUrl ? `data:image/png;base64,${room.roomPictureUrl}` : undefined;
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    console.error(error);
  } finally {
    loading.value = false;
  }
};

const validate = () => {
  errors.value = {
    roomName: '',
    roomDescription: '',
    roomPicture: '',
    roomPrice: '',
    roomCapacity: '',
    roomStar: ''
  };

  if (form.value.roomName.length < 3 || form.value.roomName.length > 20) {
    errors.value.roomName = 'Entre 3 et 20 caractères';
  }

  if (form.value.roomDescription.length < 5 || form.value.roomDescription.length > 100) {
    errors.value.roomDescription = 'Entre 5 et 100 caractères';
  }

  if (form.value.roomPrice <= 0) {
    errors.value.roomPrice = 'Prix invalide';
  }

  if (form.value.roomCapacity < 1 || form.value.roomCapacity > 20) {
    errors.value.roomCapacity = 'Entre 1 et 20';
  }

  if (form.value.roomStar < 1 || form.value.roomStar > 5) {
    errors.value.roomStar = 'Entre 1 et 5';
  }

  form.value.roomPicture = pictureByte.value

  return isFormValid.value;
};

const save = async () => {
  if (!validate()) {
    showToastMessage('Vérifiez les champs', 'error');
    return;
  }

  saving.value = true;
  try {
    const data = {
      roomName: form.value.roomName,
      roomDescription: form.value.roomDescription,
      roomPicture: form.value.roomPicture,
      roomPrice: form.value.roomPrice,
      roomCapacity: form.value.roomCapacity,
      roomStar: form.value.roomStar,
      roomIsOpen: form.value.roomIsOpen ?? true
    };

    let response;
    if (isNew.value) {
      response = await roomService.create(data);
    } else if (roomId.value) {
      response = await roomService.update(roomId.value, data);
    }
    
    showToastMessage(extractSuccessMessage(response), 'success');
    setTimeout(() => router.push('/admin/rooms'), 1000);
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const deleteRoom = async () => {
  if (isNew.value || !roomId.value) return;
  
  if (!confirm('Supprimer cette chambre ?')) return;

  try {
    const response = await roomService.delete(roomId.value);
    showToastMessage(extractSuccessMessage(response), 'success');
    setTimeout(() => router.push('/admin/rooms'), 1000);
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    console.error(error);
  }
};

const goBack = () => {
  router.push('/admin/rooms');
};

const getStars = (count: number) => {
  const safeCount = Math.max(0, Math.min(5, Number(count) || 0));

  return '⭐'.repeat(safeCount) + '☆'.repeat(5 - safeCount);
};

const showToastMessage = (message: string, type: 'success' | 'error') => {
  toastMessage.value = message;
  toastType.value = type;
  showToast.value = true;
  setTimeout(() => {
    showToast.value = false;
  }, 3000);
};

onMounted(() => {
  loadRoom();
});
</script>

<template>
  <div class="p-6 max-w-7xl mx-auto">
    <div class="mb-6">
      <button
        @click="goBack"
        class="text-blue-600 hover:text-blue-700 mb-4 flex items-center gap-2"
      >
        ← Retour à la liste
      </button>
      <h1 class="text-3xl font-bold text-gray-900 mb-2">
        {{ isNew ? 'Nouvelle chambre' : `Modifier "${form.roomName}"` }}
      </h1>
    </div>

    <div v-if="loading" class="flex justify-center py-12">
      <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
    </div>

    <div v-else class="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div class="lg:col-span-2">
        <div class="bg-white rounded-lg shadow p-6">
          <h2 class="text-xl font-semibold mb-4">Informations</h2>

          <div class="space-y-4">
            <div>
              <label for="roomName" class="block text-sm font-medium text-gray-700 mb-1">
                Nom de la chambre
                <span class="text-gray-500 text-sm ml-2">({{ nameCharCount }}/20)</span>
              </label>
              <input
                v-model="form.roomName"
                type="text"
                id="roomName"
                name="roomName"
                maxlength="20"
                class="w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500"
                :class="errors.roomName ? 'border-red-500' : 'border-gray-300'"
              >
              <p v-if="errors.roomName" class="text-sm text-red-600 mt-1">{{ errors.roomName }}</p>
            </div>

            <div>
              <label for="roomDescription" class="block text-sm font-medium text-gray-700 mb-1">
                Description
                <span class="text-gray-500 text-sm ml-2">({{ descCharCount }}/100)</span>
              </label>
              <textarea
                v-model="form.roomDescription"
                id="roomDescription"
                name="roomDescription"
                rows="3"
                maxlength="100"
                class="w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 resize-none"
                :class="errors.roomDescription ? 'border-red-500' : 'border-gray-300'"
              ></textarea>
              <p v-if="errors.roomDescription" class="text-sm text-red-600 mt-1">{{ errors.roomDescription }}</p>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label for="roomPrice" class="block text-sm font-medium text-gray-700 mb-1">Prix (€)</label>
                <input
                  v-model.number="form.roomPrice"
                  id="roomPrice"
                  name="roomPrice"
                  type="number"
                  step="0.01"
                  min="0"
                  class="w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500"
                  :class="errors.roomPrice ? 'border-red-500' : 'border-gray-300'"
                >
                <p v-if="errors.roomPrice" class="text-sm text-red-600 mt-1">{{ errors.roomPrice }}</p>
              </div>

              <div>
                <label for="roomCapacity" class="block text-sm font-medium text-gray-700 mb-1">Capacité</label>
                <input
                  v-model.number="form.roomCapacity"
                  id="roomCapacity"
                  name="roomCapacity"
                  type="number"
                  min="1"
                  max="20"
                  class="w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500"
                  :class="errors.roomCapacity ? 'border-red-500' : 'border-gray-300'"
                >
                <p v-if="errors.roomCapacity" class="text-sm text-red-600 mt-1">{{ errors.roomCapacity }}</p>
              </div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div class="space-y-4">
                <div>
                  <label for="roomStar" class="block text-sm font-medium text-gray-700 mb-1">Étoiles</label>
                  <select
                    v-model.number="form.roomStar" id="roomStar" name="roomStar"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500"
                  >
                    <option :value="1">1 ⭐</option>
                    <option :value="2">2 ⭐⭐</option>
                    <option :value="3">3 ⭐⭐⭐</option>
                    <option :value="4">4 ⭐⭐⭐⭐</option>
                    <option :value="5">5 ⭐⭐⭐⭐⭐</option>
                  </select>
                </div>

                <div>
                  <label class="flex items-center gap-3 cursor-pointer">
                    <span class="text-sm font-medium text-gray-700">Statut</span>
                    <div class="relative">
                      <input
                        v-model="form.roomIsOpen"
                        type="checkbox"
                        class="sr-only peer"
                      >
                      <div class="w-11 h-6 bg-gray-200 peer-focus:ring-2 peer-focus:ring-blue-500 rounded-full peer peer-checked:after:translate-x-full peer-checked:after:border-white after:content-[''] after:absolute after:top-[2px] after:left-[2px] after:bg-white after:border-gray-300 after:border after:rounded-full after:h-5 after:w-5 after:transition-all peer-checked:bg-green-600"></div>
                    </div>
                    <span :class="form.roomIsOpen ? 'text-green-600' : 'text-red-600'" class="text-sm font-medium">
                      {{ form.roomIsOpen ? 'Ouvert' : 'Fermé' }}
                    </span>
                  </label>
                </div>

              </div>

              <div>
                <label for="picture" class="flex-none w-full block text-sm font-medium text-gray-700 mb-1">
                  Photo
                  <span class="text-gray-500 text-sm ml-2">(2 Mo maximum)</span>
                </label>
                <input
                  type="file"
                  id="picture"
                  name="picture"
                  accept="image/png, image/jpg, image/jpeg, image/webp"
                  @change="handlePictureChange"
                  class="w-full px-3 py-2 bg-blue-700 text-white border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 cursor-pointer"
                />
                <p v-if="errorPicture" class="text-sm text-red-600 mt-1">{{ errorPicture }}</p>

                <button v-if="pictureFile || pictureSrc || errorPicture" class="btn btn-red mt-4" @click="removePicture()">Supprimer l'image</button>
              </div>

            </div>

          </div>

          <div class="flex gap-3 mt-6 pt-6 border-t">
            <button
              @click="save"
              :disabled="!isFormValid || saving"
              class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50"
            >
              {{ saving ? 'Enregistrement...' : 'Enregistrer' }}
            </button>
            <button
              @click="goBack"
              class="px-6 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300"
            >
              Annuler
            </button>
          </div>

          <div v-if="!isNew" class="mt-6 pt-6 border-t">
            <button
              @click="deleteRoom"
              class="px-6 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700"
            >
              Supprimer
            </button>
          </div>
        </div>
      </div>

      <div class="lg:col-span-1">
        <div class="bg-white rounded-lg shadow p-6 sticky top-28 z-10">
          <h2 class="text-xl font-semibold mb-4">Aperçu</h2>

          <div class="border rounded-lg p-4 space-y-3">

            <div class="h-48 bg-linear-to-br from-blue-100 to-purple-100 flex items-center justify-center overflow-hidden">
              <img v-if="pictureSrc" :src="pictureSrc" alt="" class="w-full h-full object-cover" loading="lazy">
              <span v-else class="text-6xl">🏨</span>
            </div>

            <h3 class="text-lg font-bold text-gray-900">{{ form.roomName || 'Nom de la chambre' }}</h3>
            <p class="text-sm text-gray-600">{{ form.roomDescription || 'Description de la chambre' }}</p>

            <div class="flex items-center justify-between pt-3 border-t">
              <div>
                <div class="text-2xl font-bold text-blue-600">{{ form.roomPrice.toFixed(2) }} €</div>
                <div class="text-sm text-gray-500">par nuit</div>
              </div>
              <div class="text-right">
                <div class="text-sm text-gray-600">{{ form.roomCapacity }} personne{{ form.roomCapacity > 1 ? 's' : '' }}</div>
                <div class="text-lg">{{ getStars(form.roomStar) }}</div>
              </div>
            </div>

            <div class="pt-3 border-t">
              <span
                :class="[
                  'inline-block px-3 py-1 text-sm font-medium rounded-full',
                  form.roomIsOpen ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'
                ]"
              >
                {{ form.roomIsOpen ? 'Disponible' : 'Indisponible' }}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <Transition
      enter-active-class="transition duration-300 ease-out"
      enter-from-class="translate-y-2 opacity-0"
      enter-to-class="translate-y-0 opacity-100"
      leave-active-class="transition duration-200 ease-in"
      leave-from-class="translate-y-0 opacity-100"
      leave-to-class="translate-y-2 opacity-0"
    >
      <div
        v-if="showToast"
        class="fixed bottom-4 right-4 px-6 py-3 rounded-lg shadow-lg flex items-center gap-3 z-50"
        :class="toastType === 'success' ? 'bg-green-600 text-white' : 'bg-red-600 text-white'"
      >
        <span class="text-xl">{{ toastType === 'success' ? '✓' : '✕' }}</span>
        <span>{{ toastMessage }}</span>
      </div>
    </Transition>
  </div>
</template>

