<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRoute } from 'vue-router';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';

const route = useRoute();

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

onMounted(() => {
  loadRoom();
});
</script>

<template>
  <main class="bg-slate-50/60">

    <!-- Breadcrumb -->
    <nav
      aria-label="Fil d'Ariane"
      class="mb-4 px-4 py-2 bg-gray-100 rounded-lg"
    >
      <ol class="flex items-center gap-2 text-sm">
        <li>
          <RouterLink to="/" class="text-gray-600">
            <span class="sr-only">Accueil</span>
            <span aria-hidden="true">🏠</span>
          </RouterLink>
        </li>

        <li aria-hidden="true">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            width="32"
            height="32"
            viewBox="0 0 24 24"
            class="w-4 h-4 text-gray-500"
          >
            <path
              fill="currentColor"
              d="M8.59 16.59L13.17 12L8.59 7.41L10 6l6 6l-6 6z"
            />
          </svg>
        </li>

        <li>
          <RouterLink to="/rooms" class="text-gray-600 hover:text-blue-700"> Les chambres </RouterLink>
        </li>

        <li aria-hidden="true">
          <svg
            xmlns="http://www.w3.org/2000/svg"
            width="32"
            height="32"
            viewBox="0 0 24 24"
            class="w-4 h-4 text-gray-500"
          >
            <path
              fill="currentColor"
              d="M8.59 16.59L13.17 12L8.59 7.41L10 6l6 6l-6 6z"
            />
          </svg>
        </li>

        <li>
          <span aria-current="page" class="text-gray-600"> Détail de la Chambre {{ room?.roomName ? room?.roomName : notFound ? '(non trouvée)' : '(en chargement)'  }} </span>
        </li>
      </ol>
    </nav>

    <div v-if="loading" role="status" aria-live="polite" class="max-w-7xl mx-auto px-4 py-8">
      <span class="sr-only">
        Chargement de la chambre...
      </span>
      <div aria-hidden="true" focusable="false" class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-5 py-6">
        <div class="animate-pulse space-y-4">
          <div class="h-4 bg-gray-200 rounded w-32"></div>
          <div class="h-64 bg-gray-200 rounded-2xl"></div>
          <div class="h-4 bg-gray-200 rounded w-3/4"></div>
          <div class="h-4 bg-gray-200 rounded w-2/3"></div>
        </div>
      </div>
    </div>

    <div v-else-if="notFound" id="main" aria-live="assertive" class="flex items-center justify-center">
      <section class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-8 py-10 text-center max-w-md w-full">
        <div class="text-6xl mb-4">😕</div>
        <h1 class="text-2xl font-bold text-gray-900 mb-2">
          Chambre introuvable
        </h1>
        <p class="text-gray-600 mb-6 text-sm">
          Cette chambre n'existe pas ou n'est plus disponible.
        </p>
      </section>
    </div>

    <div v-else-if="room" id="main" class="space-y-5">
      <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <section class="lg:col-span-2 space-y-4">
          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm overflow-hidden">
            <div class="h-72 sm:h-80 md:h-96 bg-linear-to-br from-blue-100 via-sky-100 to-purple-100 flex items-center justify-center overflow-hidden">
              <img
                v-if="room.roomPictureUrl"
                :src="`data:image/png;base64,${room.roomPictureUrl}`"
                :alt="`Chambre ${room.roomName}`"
                class="w-full h-full object-cover"
                loading="lazy"
              >
              <span v-else aria-hidden="true" class="text-7xl sm:text-8xl">🏨</span>
            </div>

            <div class="px-6 py-5 space-y-4">
              <div class="flex flex-col sm:flex-row sm:items-start sm:justify-between gap-4">
                <div class="flex-1">
                  <div aria-hidden="true" class="text-yellow-400 text-lg mb-1">
                    {{ '⭐' . repeat(room.roomStar) }}
                    <span class="opacity-40">
                      {{ '⭐' . repeat(5 - room.roomStar) }}
                    </span>
                  </div>

                  <p class="sr-only">Chambre {{ room.roomStar }} étoile{{ room.roomStar > 1 ? 's' : '' }}</p>

                  <h1 class="text-2xl sm:text-3xl font-bold text-gray-900 mb-1">
                    {{ room.roomName }}
                  </h1>

                  <p class="text-sm text-gray-600">
                    👤 Capacité : {{ room.roomCapacity }} personne{{ room.roomCapacity > 1 ? 's' : '' }}
                  </p>
                </div>

                <p class="text-right flex flex-col ">
                  <span class="sr-only">Prix :</span>
                  <span class="text-4xl font-bold text-blue-600">
                    {{ room.roomPrice.toFixed(0) }}€
                  </span>
                  <span class="text-sm text-gray-500">
                    par nuit
                  </span>
                </p>
              </div>
            </div>
          </div>

          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm px-6 py-5 space-y-4">
            <h2 class="text-lg font-semibold text-gray-900 mb-2">Description</h2>
            <p class="text-sm text-gray-700 leading-relaxed">
              {{ room.roomDescription }}
            </p>
          </div>
        </section>

        <section class="lg:col-span-1">
          <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm p-6 sticky top-24 space-y-4">
            <RouterLink :to="`/bookings/${room.roomId}`"
              class="block w-full rounded-lg px-5 py-3 text-center text-sm font-semibold transition shadow-sm bg-blue-600 text-white hover:bg-blue-700 hover:shadow-md"
            >
              Réserver cette chambre
            </RouterLink>

            <p class="text-xs text-gray-500 text-center">
              Annulation selon conditions de l'établissement. Aucun paiement immédiat.
            </p>
          </div>
        </section>
      </div>
    </div>
  </main>
</template>
