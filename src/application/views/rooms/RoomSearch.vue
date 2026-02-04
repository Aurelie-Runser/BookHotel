<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';

const route = useRoute();
const router = useRouter();

const rooms = ref<Room[]>([]);
const loading = ref(false);

const filters = ref({
  minPrice: undefined as number | undefined,
  maxPrice: undefined as number | undefined,
  minCapacity: undefined as number | undefined,
  maxCapacity: undefined as number | undefined,
  minStar: undefined as number | undefined,
  roomName: ''
});

const showFilters = ref(false);

const filteredRooms = computed(() => {
  let result = rooms.value.filter(room => room.roomIsOpen !== false);

  if (filters.value.minPrice) {
    result = result.filter(r => r.roomPrice >= filters.value.minPrice!);
  }
  if (filters.value.maxPrice) {
    result = result.filter(r => r.roomPrice <= filters.value.maxPrice!);
  }
  if (filters.value.minCapacity) {
    result = result.filter(r => r.roomCapacity >= filters.value.minCapacity!);
  }
  if (filters.value.maxCapacity) {
    result = result.filter(r => r.roomCapacity <= filters.value.maxCapacity!);
  }
  if (filters.value.minStar) {
    result = result.filter(r => r.roomStar >= filters.value.minStar!);
  }
  if (filters.value.roomName) {
    const query = filters.value.roomName.toLowerCase();
    result = result.filter(r => r.roomName.toLowerCase().includes(query));
  }

  return result;
});

const loadRooms = async () => {
  loading.value = true;
  try {
    const data = await roomService.getAll();
    rooms.value = Array.isArray(data) ? data : [];
  } catch (error) {
    console.error(error);
    rooms.value = [];
  } finally {
    loading.value = false;
  }
};

const resetFilters = () => {
  filters.value = {
    minPrice: undefined,
    maxPrice: undefined,
    minCapacity: undefined,
    maxCapacity: undefined,
    minStar: undefined,
    roomName: ''
  };
};

const selectStar = (star: number) => {
  filters.value.minStar = filters.value.minStar === star ? undefined : star;
};

const getStars = (count: number) => {
  return '⭐'.repeat(count);
};

const goToDetail = (id: number) => {
  router.push(`/rooms/${id}`);
};

onMounted(() => {
  loadRooms();
});
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <div class="bg-blue-600 text-white py-8">
      <div class="max-w-7xl mx-auto px-4">
        <h1 class="text-3xl font-bold">Chambres</h1>
      </div>
    </div>

    <div class="max-w-7xl mx-auto px-4 py-8">
      <div class="lg:grid lg:grid-cols-4 lg:gap-8">
        <!-- Filtres Mobile -->
        <div class="lg:hidden mb-4">
          <button
            @click="showFilters = !showFilters"
            class="w-full px-4 py-3 bg-white rounded-lg shadow flex items-center justify-between"
          >
            <span class="font-medium">Filtres</span>
            <span>{{ showFilters ? '▲' : '▼' }}</span>
          </button>
        </div>

        <!-- Sidebar Filtres -->
        <aside
          :class="[
            'lg:col-span-1',
            showFilters ? 'block' : 'hidden lg:block'
          ]"
        >
          <div class="bg-white rounded-lg shadow p-6 sticky top-28">
            <div class="flex items-center justify-between mb-6">
              <h2 class="text-xl font-bold">Filtres</h2>
              <button
                @click="resetFilters"
                class="text-sm text-blue-600 hover:text-blue-700"
              >
                Réinitialiser
              </button>
            </div>

            <div class="space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-2">
                  Nom
                </label>
                <div class="relative">
                  <input
                    v-model="filters.roomName"
                    type="text"
                    placeholder="Nom de la chambre..."
                    class="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                  >
                  <span class="absolute left-3 top-2.5 text-gray-400">🔍</span>
                </div>
              </div>

              <div>
                <label class="block text-sm font-medium text-gray-700 mb-2">
                  Prix
                </label>
                <div class="flex gap-2">
                  <input
                    v-model.number="filters.minPrice"
                    type="number"
                    placeholder="Min"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500"
                  >
                  <input
                    v-model.number="filters.maxPrice"
                    type="number"
                    placeholder="Max"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500"
                  >
                </div>
              </div>

              <!-- Capacité -->
              <div>
                <label class="block text-sm font-medium text-gray-700 mb-2">
                  Capacité
                </label>
                <div class="grid grid-cols-2 gap-2">
                  <button
                    v-for="cap in [1, 2, 3, 4]"
                    :key="cap"
                    @click="filters.minCapacity = filters.minCapacity === cap ? undefined : cap"
                    :class="[
                      'px-4 py-2 border rounded-lg text-sm font-medium transition',
                      filters.minCapacity === cap
                        ? 'bg-blue-600 text-white border-blue-600'
                        : 'bg-white text-gray-700 border-gray-300 hover:border-blue-600'
                    ]"
                  >
                    {{ cap }}{{ cap === 4 ? '+' : '' }} pers.
                  </button>
                </div>
              </div>

              <div>
                <label class="block text-sm font-medium text-gray-700 mb-2">
                  Étoiles
                </label>
                <div class="flex gap-1">
                  <button
                    v-for="star in [1, 2, 3, 4, 5]"
                    :key="star"
                    @click="selectStar(star)"
                    :class="[
                      'text-2xl transition',
                      filters.minStar && star <= filters.minStar
                        ? 'text-yellow-400'
                        : 'text-gray-300 hover:text-yellow-400'
                    ]"
                  >
                    ⭐
                  </button>
                </div>
              </div>
            </div>
          </div>
        </aside>

        <!-- Grille de chambres -->
        <main class="lg:col-span-3">
          <!-- Loading -->
          <div v-if="loading" class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            <div v-for="i in 6" :key="i" class="bg-white rounded-lg shadow overflow-hidden animate-pulse">
              <div class="h-48 bg-gray-200"></div>
              <div class="p-4 space-y-3">
                <div class="h-4 bg-gray-200 rounded w-3/4"></div>
                <div class="h-4 bg-gray-200 rounded"></div>
                <div class="h-4 bg-gray-200 rounded w-1/2"></div>
              </div>
            </div>
          </div>

          <!-- Résultats -->
          <div v-else-if="filteredRooms.length > 0">
            <p class="text-gray-600 mb-4">
              {{ filteredRooms.length }} chambre{{ filteredRooms.length > 1 ? 's' : '' }} disponible{{ filteredRooms.length > 1 ? 's' : '' }}
            </p>

            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              <div
                v-for="room in filteredRooms"
                :key="room.roomId"
                class="bg-white rounded-lg shadow hover:shadow-xl transition cursor-pointer overflow-hidden"
                @click="goToDetail(room.roomId)"
              >
                <!-- Image placeholder -->
                <div class="h-48 bg-linear-to-br from-blue-100 to-purple-100 flex items-center justify-center">
                  <img v-if="room.roomPictureUrl" :src="`data:image/png;base64,${room.roomPictureUrl}`" alt="photo de la chambre" class="w-full h-full object-cover">
                  <span v-else class="text-9xl">🏨</span>
                </div>

                <div class="p-4">
                  <div class="flex items-start justify-between mb-2">
                    <div>
                      <div class="text-yellow-400 text-sm mb-1">
                        {{ getStars(room.roomStar) }}
                      </div>
                      <h3 class="text-lg font-bold text-gray-900">
                        {{ room.roomName }}
                      </h3>
                    </div>
                  </div>

                  <p class="text-gray-600 text-sm mb-4 line-clamp-2">
                    {{ room.roomDescription }}
                  </p>

                  <div class="flex items-center justify-between">
                    <div class="text-sm text-gray-600">
                      👤 {{ room.roomCapacity }} personne{{ room.roomCapacity > 1 ? 's' : '' }}
                    </div>
                    <div class="text-right">
                      <div class="text-2xl font-bold text-blue-600">
                        {{ room.roomPrice.toFixed(0) }}€
                      </div>
                      <div class="text-xs text-gray-500">par nuit</div>
                    </div>
                  </div>

                  <button class="mt-4 w-full px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition">
                    Voir détails
                  </button>
                </div>
              </div>
            </div>
          </div>

          <div v-else class="bg-white rounded-lg shadow p-12 text-center">
            <div class="text-6xl mb-4">🔍</div>
            <h3 class="text-xl font-bold text-gray-900 mb-2">
              Aucune chambre
            </h3>
            <p class="text-gray-600 mb-6">
              Modifiez vos critères
            </p>
            <button
              @click="resetFilters"
              class="px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition"
            >
              Réinitialiser les filtres
            </button>
          </div>
        </main>
      </div>
    </div>
  </div>
</template>

<style scoped>
.line-clamp-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>

