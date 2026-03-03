<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { roomService } from '@/domain/services/roomService';
import { extraService } from '@/domain/services/extraService';
import { bookingService } from '@/domain/services/bookingService';
import { useAuth } from '@/application/composables/useAuth';
import type { Room } from '@/domain/models/roomModels';
import type { Extra } from '@/domain/models/extraModels';
import type { CreateBookingDto } from '@/domain/models/bookingModels';

const route = useRoute();
const router = useRouter();
const { isLogin } = useAuth();

const room = ref<Room | null>(null);
const loading = ref(false);
const notFound = ref(false);

const extras = ref<Extra[]>([]);
const selectedExtras = ref<number[]>([]);
const startDate = ref('');
const endDate = ref('');
const bookingLoading = ref(false);
const bookingError = ref('');
const showBookingForm = ref(false);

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

const loadExtras = async () => {
  try {
    extras.value = await extraService.getAll();
  } catch (err) {
    console.error('Erreur lors du chargement des extras:', err);
  }
};

const toggleExtra = (id: number) => {
  const index = selectedExtras.value.indexOf(id);
  if (index === -1) {
    selectedExtras.value.push(id);
  } else {
    selectedExtras.value.splice(index, 1);
  }
};

const numberOfNights = computed(() => {
  if (!startDate.value || !endDate.value) return 0;
  const start = new Date(startDate.value);
  const end = new Date(endDate.value);
  const diff = end.getTime() - start.getTime();
  return Math.max(0, Math.ceil(diff / (1000 * 60 * 60 * 24)));
});

const extrasTotal = computed(() => {
  return extras.value
    .filter(e => selectedExtras.value.includes(e.extraId))
    .reduce((sum, e) => sum + (e.extraPrice ?? 0), 0);
});

const totalPrice = computed(() => {
  if (!room.value || numberOfNights.value <= 0) return 0;
  return room.value.roomPrice * numberOfNights.value + extrasTotal.value;
});

const tomorrowDate = computed(() => {
  const d = new Date();
  d.setDate(d.getDate() + 1);
  return d.toISOString().split('T')[0];
});

const handleBooking = async () => {
  if (!startDate.value || !endDate.value) {
    bookingError.value = 'Veuillez remplir les dates d\'arrivee et de depart.';
    return;
  }

  if (!room.value) return;

  bookingLoading.value = true;
  bookingError.value = '';

  try {
    const dto: CreateBookingDto = {
      bookingStartDate: startDate.value,
      bookingEndDate: endDate.value,
      bookingRoomId: room.value.roomId,
      extrasId: selectedExtras.value.length > 0 ? selectedExtras.value : undefined
    };

    const result = await bookingService.createBooking(dto);
    window.location.href = result.checkoutUrl;
  } catch (err: any) {
    bookingError.value = err.response?.data?.message || 'Une erreur est survenue lors de la creation de la reservation.';
  } finally {
    bookingLoading.value = false;
  }
};

const goBack = () => {
  router.push('/rooms');
};

const getStars = (count: number) => {
  return '⭐'.repeat(count) + '☆'.repeat(5 - count);
};

onMounted(() => {
  loadRoom();
  loadExtras();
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

          <!-- Room closed -->
          <div v-if="room.roomIsOpen === false">
            <button
              disabled
              class="w-full px-8 py-4 rounded-lg font-semibold text-lg bg-gray-300 text-gray-500 cursor-not-allowed"
            >
              Indisponible
            </button>
            <p class="text-sm text-gray-500 text-center mt-4">
              Cette chambre n'est pas disponible a la reservation pour le moment
            </p>
          </div>

          <!-- Not logged in -->
          <div v-else-if="!isLogin">
            <router-link
              to="/login"
              class="block w-full px-8 py-4 rounded-lg font-semibold text-lg text-center bg-blue-600 text-white hover:bg-blue-700 transition"
            >
              Connectez-vous pour reserver
            </router-link>
          </div>

          <!-- Logged in - booking flow -->
          <div v-else>
            <button
              v-if="!showBookingForm"
              @click="showBookingForm = true"
              class="w-full px-8 py-4 rounded-lg font-semibold text-lg bg-blue-600 text-white hover:bg-blue-700 transition"
            >
              Reserver cette chambre
            </button>

            <div v-if="showBookingForm" class="mt-6 border border-gray-200 rounded-xl p-6 space-y-6">
              <h3 class="text-xl font-bold text-gray-900">Reservation</h3>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 mb-1">Date d'arrivee</label>
                  <input
                    v-model="startDate"
                    type="date"
                    :min="tomorrowDate"
                    class="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
                  />
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 mb-1">Date de depart</label>
                  <input
                    v-model="endDate"
                    type="date"
                    :min="startDate || tomorrowDate"
                    class="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none"
                  />
                </div>
              </div>

              <div v-if="extras.length > 0">
                <label class="block text-sm font-medium text-gray-700 mb-3">Extras</label>
                <div class="space-y-2">
                  <label
                    v-for="extra in extras"
                    :key="extra.extraId"
                    class="flex items-center gap-3 p-3 rounded-lg border border-gray-200 hover:bg-gray-50 cursor-pointer transition"
                    :class="{ 'border-blue-400 bg-blue-50': selectedExtras.includes(extra.extraId) }"
                  >
                    <input
                      type="checkbox"
                      :checked="selectedExtras.includes(extra.extraId)"
                      @change="toggleExtra(extra.extraId)"
                      class="w-5 h-5 text-blue-600 rounded border-gray-300 focus:ring-blue-500"
                    />
                    <div class="flex-1">
                      <div class="font-medium text-gray-900">{{ extra.extraName }}</div>
                      <div class="text-sm text-gray-500">{{ extra.extraDescription }}</div>
                    </div>
                    <span v-if="extra.extraPrice" class="text-sm font-semibold text-gray-700">{{ extra.extraPrice.toFixed(2) }} €</span>
                  </label>
                </div>
              </div>

              <div v-if="numberOfNights > 0" class="bg-gray-50 rounded-lg p-4 space-y-2">
                <div class="flex justify-between items-center text-gray-700">
                  <span>{{ room.roomPrice.toFixed(0) }}€ x {{ numberOfNights }} nuit{{ numberOfNights > 1 ? 's' : '' }}</span>
                  <span class="font-semibold">{{ (room.roomPrice * numberOfNights).toFixed(2) }} €</span>
                </div>
                <div v-if="extrasTotal > 0" class="flex justify-between items-center text-gray-700">
                  <span>Extras ({{ selectedExtras.length }})</span>
                  <span class="font-semibold">{{ extrasTotal.toFixed(2) }} €</span>
                </div>
                <div class="border-t border-gray-200 mt-3 pt-3 flex justify-between items-center">
                  <span class="font-bold text-gray-900">Total</span>
                  <span class="text-xl font-bold text-blue-600">{{ totalPrice.toFixed(2) }} €</span>
                </div>
              </div>

              <p v-if="bookingError" class="text-sm text-red-600 bg-red-50 border border-red-200 rounded-lg p-3">
                {{ bookingError }}
              </p>

              <button
                @click="handleBooking"
                :disabled="bookingLoading"
                :class="[
                  'w-full px-8 py-4 rounded-lg font-semibold text-lg transition',
                  bookingLoading
                    ? 'bg-gray-400 text-white cursor-not-allowed'
                    : 'bg-green-600 text-white hover:bg-green-700'
                ]"
              >
                <span v-if="bookingLoading" class="flex items-center justify-center gap-2">
                  <span class="inline-block w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin"></span>
                  Traitement en cours...
                </span>
                <span v-else>Confirmer et payer</span>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

