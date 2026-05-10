<script setup lang="ts">
import { ref, computed, onMounted, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { roomService } from "@/domain/services/roomService";
import type { Room } from "@/domain/models/roomModels";
import ToastComp from "@/application/components/ToastComp.vue";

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
  roomName: "",
});

const showFilters = ref(false);

const filteredRooms = computed(() => {
  let result = rooms.value.filter((room) => room.roomIsOpen !== false);

  if (filters.value.minPrice) {
    result = result.filter((r) => r.roomPrice >= filters.value.minPrice!);
  }
  if (filters.value.maxPrice) {
    result = result.filter((r) => r.roomPrice <= filters.value.maxPrice!);
  }
  if (filters.value.minCapacity) {
    result = result.filter((r) => r.roomCapacity == filters.value.minCapacity!);
  }
  if (filters.value.maxCapacity) {
    result = result.filter((r) => r.roomCapacity <= filters.value.maxCapacity!);
  }
  if (filters.value.minStar) {
    result = result.filter((r) => r.roomStar == filters.value.minStar!);
  }
  if (filters.value.roomName) {
    const query = filters.value.roomName.toLowerCase();
    result = result.filter((r) => r.roomName.toLowerCase().includes(query));
  }

  return result;
});

const loadRooms = async () => {
  loading.value = true;
  try {
    const data = await roomService.getAll();
    rooms.value = Array.isArray(data) ? data : [];
  } catch (error) {
    showToastMessage("Échec de la récupération des chambres.", "error");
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
    roomName: "",
  };
};

const getStars = (count: number) => {
  return "⭐".repeat(count);
};

onMounted(() => {
  loadRooms();
});

const showToast = ref(false);
const toastMessage = ref("");
const toastType = ref<"success" | "error">("success");

const showToastMessage = (message: string, type: "success" | "error") => {
  toastMessage.value = message;
  toastType.value = type;
  showToast.value = true;
  setTimeout(() => {
    showToast.value = false;
  }, 3000);
};
</script>

<template>
  <div class="min-h-screen">
    <div class="max-w-7xl mx-auto px-4 pt-6 pb-3">
      <div
        class="flex items-center gap-2 text-sm mb-4 px-4 py-2 bg-gray-100 rounded-lg"
      >
        <RouterLink to="/" class="text-gray-600">🏠</RouterLink>
        <span aria-hidden="true" focusable="false">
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
        </span>
        <span class="text-gray-600">Les chambres</span>
      </div>

      <header
        class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-lg shadow-blue-950/5 px-5 py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3"
      >
        <div>
          <p
            class="text-[11px] font-semibold tracking-[0.3em] uppercase text-blue-600 mb-1"
          >
            Chambres
          </p>
          <h1 class="text-2xl sm:text-3xl font-bold text-gray-900">
            Trouvez votre séjour à Strasbourg
          </h1>
          <p class="text-xs sm:text-sm text-gray-500 mt-1">
            Filtrez par prix, capacité et nombre d’étoiles pour affiner votre
            recherche.
          </p>
        </div>
        <div class="flex flex-wrap items-center gap-3 sm:justify-end">
          <div
            class="inline-flex items-center gap-1 rounded-full bg-blue-50 border border-blue-100 px-3 py-1"
          >
            <span class="w-2 h-2 rounded-full bg-green-500"></span>
            <span class="text-xs font-medium text-blue-700">
              {{ filteredRooms.length }} chambre{{
                filteredRooms.length > 1 ? "s" : ""
              }}
              disponible{{ filteredRooms.length > 1 ? "s" : "" }}
            </span>
          </div>
        </div>
      </header>
    </div>

    <div class="max-w-7xl mx-auto px-4 pb-8">
      <div class="lg:grid lg:grid-cols-4 lg:gap-8">
        <!-- Filtres Mobile -->
        <div class="lg:hidden mb-4">
          <button
            :aria-expanded="showFilters"
            aria-controls="panel-filters"
            @click="showFilters = !showFilters"
            class="w-full px-4 py-3 bg-white rounded-lg shadow flex items-center justify-between"
          >
            <span class="font-medium">Filtres</span>
            <span>{{ showFilters ? "▲" : "▼" }}</span>
          </button>
        </div>

        <!-- Sidebar Filtres -->
        <aside
          id="panel-filters"
          :class="['lg:col-span-1', showFilters ? 'block' : 'hidden lg:block']"
        >
          <div
            class="bg-white/95 backdrop-blur rounded-2xl shadow-md border border-white/60 p-6 sticky top-28"
          >
            <div class="flex items-center justify-between mb-6">
              <h2 class="text-base font-semibold text-gray-900">Filtres</h2>
              <button
                @click="resetFilters"
                class="text-xs font-medium text-blue-600 hover:text-blue-700"
              >
                Réinitialiser
              </button>
            </div>

            <div class="space-y-4">
              <div>
                <label
                  for="roomName"
                  class="block text-xs font-medium text-gray-700 mb-1.5"
                >
                  Nom
                </label>
                <div class="relative">
                  <input
                    id="roomName"
                    name="roomName"
                    v-model="filters.roomName"
                    type="text"
                    placeholder="Nom de la chambre..."
                    class="w-full pl-9 pr-3 py-2 border border-gray-200 rounded-lg bg-gray-50/70 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                  />
                  <span class="absolute left-3 top-2.5 text-gray-400 text-sm"
                    >🔍</span
                  >
                </div>
              </div>

              <div>
                <p class="block text-xs font-medium text-gray-700 mb-1.5">
                  <span class="sr-only">Fourchette de</span> Prix
                </p>
                <div class="flex gap-2">
                  <label for="roomPriceMin" class="sr-only"
                    >Prix minimum en euro</label
                  >
                  <input
                    id="roomPriceMin"
                    name="roomPriceMin"
                    v-model.number="filters.minPrice"
                    type="number"
                    placeholder="Min"
                    class="w-full px-3 py-2 border border-gray-200 rounded-lg bg-gray-50/70 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />

                  <label for="roomPriceMax" class="sr-only"
                    >Prix maximum en euro</label
                  >
                  <input
                    id="roomPriceMax"
                    name="roomPriceMax"
                    v-model.number="filters.maxPrice"
                    type="number"
                    placeholder="Max"
                    class="w-full px-3 py-2 border border-gray-200 rounded-lg bg-gray-50/70 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              </div>

              <!-- Capacité -->
              <fieldset class="space-y-2">
                <legend class="block text-xs font-medium text-gray-700">
                  Capacité
                </legend>

                <div class="grid grid-cols-2 gap-2">
                  <label class="col-span-full cursor-pointer">
                    <input
                      type="radio"
                      name="capacity"
                      class="sr-only input-next-label"
                      :value="undefined"
                      v-model="filters.minCapacity"
                    />

                    <span
                      :class="[
                        'block px-3 py-1.5 border rounded-full text-xs font-medium text-center transition',
                        filters.minCapacity == null
                          ? 'bg-blue-600 text-white border-blue-600'
                          : 'bg-white text-gray-700 border-gray-300 hover:border-blue-600',
                      ]"
                    >
                      Tous
                    </span>
                  </label>

                  <label
                    v-for="cap in [1, 2, 3, 4]"
                    :key="cap"
                    class="cursor-pointer"
                  >
                    <input
                      type="radio"
                      name="capacity"
                      class="sr-only input-next-label"
                      :value="cap"
                      v-model="filters.minCapacity"
                    />

                    <span
                      :class="[
                        'block px-3 py-1.5 border rounded-full text-xs font-medium text-center transition',
                        filters.minCapacity === cap
                          ? 'bg-blue-600 text-white border-blue-600'
                          : 'bg-white text-gray-700 border-gray-300 hover:border-blue-600',
                      ]"
                    >
                      {{ cap }}{{ cap === 4 ? "+" : "" }} pers.
                    </span>
                  </label>
                </div>
              </fieldset>

              <fieldset class="space-y-2">
                <legend class="block text-xs font-medium text-gray-700">
                  Étoiles
                </legend>

                <div class="flex gap-1">
                  <label class="cursor-pointer">
                    <input
                      type="radio"
                      name="stars"
                      class="sr-only input-next-label"
                      :value="undefined"
                      v-model="filters.minStar"
                    />

                    <span
                      :class="[
                        'block px-3 py-1.5 border rounded-full text-xs font-medium text-center transition',
                        filters.minStar == null
                          ? 'bg-yellow-500 text-white border-yellow-500'
                          : 'bg-white text-gray-700 border-gray-300',
                      ]"
                    >
                      Toutes
                    </span>
                  </label>

                  <label
                    v-for="star in [1, 2, 3, 4, 5]"
                    :key="star"
                    class="cursor-pointer"
                  >
                    <input
                      type="radio"
                      name="stars"
                      class="sr-only input-next-label"
                      :value="star"
                      v-model="filters.minStar"
                    />

                    <span class="sr-only">
                      {{ star }} étoile{{ star > 1 ? 's' : '' }}
                    </span>

                    <span
                      class="text-xl transition rounded-2xl"
                      :class="
                        filters.minStar && star <= filters.minStar
                          ? ''
                          : 'opacity-40'
                      "
                      aria-hidden="true"
                      >⭐</span
                    >
                  </label>
                </div>
              </fieldset>
            </div>
          </div>
        </aside>

        <!-- Grille de chambres -->
        <main class="lg:col-span-3">
          <!-- Loading -->
          <div
            v-if="loading"
            class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6"
            role="status"
            aria-live="polite"
          >
            <span class="sr-only">
              Chargement des chambres...
            </span>

            <div
              v-for="i in 6"
              :key="i"
              class="bg-white/80 backdrop-blur rounded-2xl shadow-md border border-white/60 overflow-hidden animate-pulse"
            >
              <div class="h-40 bg-gray-200"></div>
              <div class="p-4 space-y-3">
                <div class="h-4 bg-gray-200 rounded w-3/4"></div>
                <div class="h-4 bg-gray-200 rounded"></div>
                <div class="h-4 bg-gray-200 rounded w-1/2"></div>
              </div>
            </div>
          </div>

          <!-- Résultats -->
          <div v-else-if="filteredRooms.length > 0">
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              <article
                v-for="room in filteredRooms"
                :key="room.roomId"
                data-testid="room-card"
                class="group bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-md hover:shadow-xl hover:-translate-y-0.5 transition overflow-hidden"
              >
                <!-- Image placeholder -->
                <div
                  class="relative h-44 bg-linear-to-br from-blue-100 to-purple-100 flex items-center justify-center overflow-hidden"
                >
                  <img
                    v-if="room.roomPictureUrl"
                    :src="`data:image/png;base64,${room.roomPictureUrl}`"
                    alt="photo de la chambre"
                    class="w-full h-full object-cover"
                  />
                  <span v-else class="text-7xl">🏨</span>
                  <div
                    class="absolute inset-0 bg-gradient-to-t from-black/40 via-black/5 to-transparent opacity-0 group-hover:opacity-100 transition"
                  ></div>
                  <div class="absolute bottom-3 left-3 flex items-center gap-2">
                    <span class="sr-only">Qualité : {{ room.roomStar }}/5</span>
                    <span
                      aria-hidden="true"
                      class="inline-flex items-center px-2 py-0.5 rounded-full text-[11px] font-semibold text-yellow-400 bg-black/40 backdrop-blur"
                    >
                      {{ getStars(room.roomStar) }}
                    </span>
                  </div>
                </div>

                <div class="p-4 space-y-3">
                  <div class="flex items-start justify-between gap-2">
                    <div>
                      <h3
                        class="text-base font-semibold text-gray-900"
                      >
                        {{ room.roomName }}
                      </h3>
                      <p class="text-[11px] text-gray-500 mt-0.5">
                        Capacité {{ room.roomCapacity }} personne{{
                          room.roomCapacity > 1 ? "s" : ""
                        }}
                      </p>
                    </div>
                    <p class="text-right flex flex-col">
                      <span class="sr-only">Prix :</span>
                      <span class="text-lg font-bold text-blue-600">
                        {{ room.roomPrice.toFixed(0) }}€
                      </span>
                      <span class="text-[11px] text-gray-500">par nuit</span>
                    </p>
                  </div>

                  <p
                    class="text-gray-600 text-xs line-clamp-2"
                  >
                    {{ room.roomDescription }}
                  </p>

                  <RouterLink :to="`/rooms/${room.roomId}`"
                    class="mt-1 w-full px-4 py-2 bg-blue-600 text-white rounded-lg text-xs font-medium hover:bg-blue-700 transition flex items-center justify-center gap-1"
                  >
                    <svg
                      aria-hidden="true"
                      focusable="false"
                      xmlns="http://www.w3.org/2000/svg"
                      width="16"
                      height="16"
                      viewBox="0 0 24 24"
                      class="shrink-0"
                    >
                      <path
                        fill="currentColor"
                        d="M11 20v-6H5v-4h6V4h4v6h6v4h-6v6z"
                      />
                    </svg>
                    Voir détails
                  </RouterLink>
                </div>
              </article>
            </div>
          </div>

          <div
            v-else-if="!toastMessage"
            class="bg-white rounded-lg shadow p-12 text-center"
          >
            <div class="text-6xl mb-4">🔍</div>
            <h2 class="text-xl font-bold text-gray-900 mb-2">Aucune chambre</h2>
            <p class="text-gray-600 mb-6">Modifiez vos critères</p>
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

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />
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
