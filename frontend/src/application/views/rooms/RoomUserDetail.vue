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
  <div class="min-h-[calc(100vh-4rem)] bg-slate-50/60">
    <div v-if="loading" class="max-w-7xl mx-auto px-4 py-8">
      <div class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-5 py-6">
        <div class="animate-pulse space-y-4">
          <div class="h-4 bg-gray-200 rounded w-32"></div>
          <div class="h-64 bg-gray-200 rounded-2xl"></div>
          <div class="h-4 bg-gray-200 rounded w-3/4"></div>
          <div class="h-4 bg-gray-200 rounded w-2/3"></div>
        </div>
      </div>
    </div>

    <div v-else-if="notFound" class="max-w-7xl mx-auto px-4 py-16 flex items-center justify-center">
      <div class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-8 py-10 text-center max-w-md w-full">
        <div class="text-6xl mb-4">😕</div>
        <h1 class="text-2xl font-bold text-gray-900 mb-2">
          Chambre introuvable
        </h1>
        <p class="text-gray-600 mb-6 text-sm">
          Cette chambre n'existe pas ou n'est plus disponible.
        </p>
        <button
          @click="goBack"
          class="inline-flex items-center justify-center gap-2 rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white shadow-sm hover:bg-blue-700 hover:shadow-md transition"
        >
          ← Retour à la recherche
        </button>
      </div>
    </div>

    <div v-else-if="room" class="max-w-7xl mx-auto px-4 py-6 space-y-5">
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
        <button
          @click="goBack"
          class="inline-flex items-center gap-2 text-xs font-medium text-blue-700 hover:text-blue-800"
        >
          <span class="text-sm">←</span>
          <span>Retour à la recherche</span>
        </button>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div class="lg:col-span-2 space-y-4">
          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm overflow-hidden">
            <div class="h-72 sm:h-80 md:h-96 bg-linear-to-br from-blue-100 via-sky-100 to-purple-100 flex items-center justify-center overflow-hidden">
              <img
                v-if="room.roomPictureUrl"
                :src="`data:image/png;base64,${room.roomPictureUrl}`"
                alt="photo de la chambre"
                class="w-full h-full object-cover"
              >
              <span v-else class="text-7xl sm:text-8xl">🏨</span>
            </div>

            <div class="px-6 py-5 space-y-4">
              <div class="flex flex-col sm:flex-row sm:items-start sm:justify-between gap-4">
                <div class="flex-1">
                  <div class="text-yellow-400 text-lg mb-1">
                    {{ getStars(room.roomStar) }}
                  </div>
                  <h1 class="text-2xl sm:text-3xl font-bold text-gray-900 mb-1">
                    {{ room.roomName }}
                  </h1>
                  <p class="text-sm text-gray-600">
                    Chambre pour {{ room.roomCapacity }} personne{{ room.roomCapacity > 1 ? 's' : '' }} à Strasbourg.
                  </p>
                  <div
                    v-if="room.roomIsOpen !== undefined"
                    class="mt-3"
                  >
                    <span
                      :class="[
                        'inline-flex items-center gap-2 px-3 py-1 text-xs font-medium rounded-full',
                        room.roomIsOpen ? 'bg-emerald-50 text-emerald-800 border border-emerald-100' : 'bg-rose-50 text-rose-800 border border-rose-100'
                      ]"
                    >
                      <span class="w-1.5 h-1.5 rounded-full" :class="room.roomIsOpen ? 'bg-emerald-500' : 'bg-rose-500'"></span>
                      <span>{{ room.roomIsOpen ? 'Disponible' : 'Indisponible' }}</span>
                    </span>
                  </div>
                </div>

                <div class="text-right hidden lg:block">
                  <div class="text-4xl font-bold text-blue-600">
                    {{ room.roomPrice.toFixed(0) }}€
                  </div>
                  <div class="text-xs text-gray-500">
                    par nuit
                  </div>
                </div>
              </div>
            </div>
          </div>

          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm px-6 py-5 space-y-4">
            <div class="border-b border-gray-100 pb-4">
              <h2 class="text-lg font-semibold text-gray-900 mb-2">Description</h2>
              <p class="text-sm text-gray-700 leading-relaxed">
                {{ room.roomDescription }}
              </p>
            </div>

            <div>
              <h2 class="text-lg font-semibold text-gray-900 mb-3">Informations</h2>
              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="flex items-center gap-3 p-4 rounded-xl bg-slate-50/70 border border-slate-100">
                  <span class="text-2xl">👤</span>
                  <div>
                    <div class="text-xs text-gray-500">Capacité</div>
                    <div class="text-sm font-semibold text-gray-900">
                      {{ room.roomCapacity }} personne{{ room.roomCapacity > 1 ? 's' : '' }}
                    </div>
                  </div>
                </div>

                <div class="flex items-center gap-3 p-4 rounded-xl bg-slate-50/70 border border-slate-100">
                  <span class="text-2xl">⭐</span>
                  <div>
                    <div class="text-xs text-gray-500">Catégorie</div>
                    <div class="text-sm font-semibold text-gray-900">
                      {{ room.roomStar }} étoile{{ room.roomStar > 1 ? 's' : '' }}
                    </div>
                  </div>
                </div>

                <div class="flex items-center gap-3 p-4 rounded-xl bg-slate-50/70 border border-slate-100">
                  <span class="text-2xl">💰</span>
                  <div>
                    <div class="text-xs text-gray-500">Prix</div>
                    <div class="text-sm font-semibold text-gray-900">
                      {{ room.roomPrice.toFixed(0) }}€ / nuit
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="lg:col-span-1">
          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm p-6 sticky top-24 space-y-4">
            <button
              :disabled="room.roomIsOpen === false"
              :class="[
                'w-full inline-flex items-center justify-center gap-2 rounded-lg px-5 py-3 text-sm font-semibold transition shadow-sm',
                room.roomIsOpen === false
                  ? 'bg-gray-200 text-gray-500 cursor-not-allowed'
                  : 'bg-blue-600 text-white hover:bg-blue-700 hover:shadow-md'
              ]"
              @click="handleBookClick"
            >
              {{ room.roomIsOpen === false ? 'Indisponible' : 'Réserver cette chambre' }}
            </button>

            <p v-if="room.roomIsOpen === false" id="text-room-not-open" class="text-[11px] text-gray-500 text-center">
              Cette chambre n'est pas disponible à la réservation pour le moment.
            </p>

            <p v-else class="text-[11px] text-gray-500 text-center">
              Annulation selon conditions de l'établissement. Aucun paiement immédiat.
            </p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
