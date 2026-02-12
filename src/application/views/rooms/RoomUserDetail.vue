<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';

const route = useRoute();
const router = useRouter();

const room = ref<Room | null>(null);
const loading = ref(false);
const notFound = ref(false);

const loadRoom = async () => {
  const id = Number(route.params.id);
  if (isNaN(id)) {
    notFound.value = true;
    return;
  }

  loading.value = true;
  try {
    room.value = await roomService.getById(id);
    if (!room.value) {
      notFound.value = true;
    }
  } catch (error) {
    console.error(error);
    notFound.value = true;
  } finally {
    loading.value = false;
  }
};

const handleBookClick = () => {
  router.push(`/bookings/${room.value?.roomId}`);
};

const goBack = () => {
  router.push('/rooms');
};

const getStars = (count: number) => {
  return '⭐'.repeat(count) + '☆'.repeat(5 - count);
};

onMounted(() => {
  loadRoom();
});
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <!-- Loading -->
    <div v-if="loading" class="max-w-4xl mx-auto px-4 py-8">
      <div class="animate-pulse">
        <div class="h-8 bg-gray-200 rounded w-32 mb-4"></div>
        <div class="h-96 bg-gray-200 rounded-lg mb-6"></div>
        <div class="h-8 bg-gray-200 rounded w-3/4 mb-4"></div>
        <div class="h-4 bg-gray-200 rounded mb-2"></div>
        <div class="h-4 bg-gray-200 rounded mb-2"></div>
        <div class="h-4 bg-gray-200 rounded w-2/3"></div>
      </div>
    </div>

    <div v-else-if="notFound" class="max-w-4xl mx-auto px-4 py-16 text-center">
      <div class="text-6xl mb-4">😕</div>
      <h1 class="text-3xl font-bold text-gray-900 mb-2">
        Chambre introuvable
      </h1>
      <p class="text-gray-600 mb-6">
        Cette chambre n'existe pas
      </p>
      <button
        @click="goBack"
        class="px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
      >
        ← Retour à la recherche
      </button>
    </div>

    <!-- Détail de la chambre -->
    <div v-else-if="room" class="max-w-4xl mx-auto px-4 py-8">
      <button
        @click="goBack"
        class="text-blue-600 hover:text-blue-700 mb-4 flex items-center gap-2"
      >
        ← Retour à la recherche
      </button>

      <div class="bg-white rounded-lg shadow-lg overflow-hidden">
        <!-- Image -->
        <div class="h-96 bg-linear-to-br from-blue-100 to-purple-100 flex items-center justify-center overflow-hidden">
          <img v-if="room.roomPictureUrl" :src="`data:image/png;base64,${room.roomPictureUrl}`" alt="photo de la chambre" class="w-full h-full object-cover">
          <span v-else class="text-9xl">🏨</span>
        </div>

        <!-- Contenu -->
        <div class="p-8">
          <div class="flex items-start justify-between mb-6">
            <div class="flex-1">
              <div class="text-yellow-400 text-lg mb-2">
                {{ getStars(room.roomStar) }}
              </div>
              <h1 class="text-4xl font-bold text-gray-900 mb-2">
                {{ room.roomName }}
              </h1>
              <div
                v-if="room.roomIsOpen !== undefined"
                :class="[
                  'inline-block px-3 py-1 text-sm font-medium rounded-full',
                  room.roomIsOpen
                    ? 'bg-green-100 text-green-800'
                    : 'bg-red-100 text-red-800'
                ]"
              >
                {{ room.roomIsOpen ? '✓ Disponible' : '✕ Indisponible' }}
              </div>
            </div>

            <div class="text-right">
              <div class="text-5xl font-bold text-blue-600">
                {{ room.roomPrice.toFixed(0) }}€
              </div>
              <div class="text-gray-500">par nuit</div>
            </div>
          </div>

          <div class="border-t border-b border-gray-200 py-6 mb-6">
            <h2 class="text-xl font-bold text-gray-900 mb-4">Description</h2>
            <p class="text-gray-700 leading-relaxed">
              {{ room.roomDescription }}
            </p>
          </div>

          <div class="mb-8">
            <h2 class="text-xl font-bold text-gray-900 mb-4">Informations</h2>
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div class="flex items-center gap-3 p-4 bg-gray-50 rounded-lg">
                <span class="text-3xl">👤</span>
                <div>
                  <div class="text-sm text-gray-600">Capacité</div>
                  <div class="font-semibold">{{ room.roomCapacity }} personne{{ room.roomCapacity > 1 ? 's' : '' }}</div>
                </div>
              </div>

              <div class="flex items-center gap-3 p-4 bg-gray-50 rounded-lg">
                <span class="text-3xl">⭐</span>
                <div>
                  <div class="text-sm text-gray-600">Catégorie</div>
                  <div class="font-semibold">{{ room.roomStar }} étoile{{ room.roomStar > 1 ? 's' : '' }}</div>
                </div>
              </div>

              <div class="flex items-center gap-3 p-4 bg-gray-50 rounded-lg">
                <span class="text-3xl">💰</span>
                <div>
                  <div class="text-sm text-gray-600">Prix</div>
                  <div class="font-semibold">{{ room.roomPrice.toFixed(0) }}€ / nuit</div>
                </div>
              </div>
            </div>
          </div>

          <div class="flex gap-4">
            <button
              :disabled="room.roomIsOpen === false"
              :class="[
                'flex-1 px-8 py-4 rounded-lg font-semibold text-lg transition',
                room.roomIsOpen === false
                  ? 'bg-gray-300 text-gray-500 cursor-not-allowed'
                  : 'bg-blue-600 text-white hover:bg-blue-700'
              ]"
              @click="handleBookClick"
            >
              {{ room.roomIsOpen === false ? 'Indisponible' : 'Réserver cette chambre' }}
            </button>
          </div>

          <p v-if="room.roomIsOpen === false" class="text-sm text-gray-500 text-center mt-4">
            Cette chambre n'est pas disponible à la réservation pour le moment
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

