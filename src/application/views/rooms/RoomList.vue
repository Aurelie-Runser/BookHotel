<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';
import { extractErrorMessage } from '@/infrastructure/utils/errorHandler';

const router = useRouter();
const rooms = ref<Room[]>([]);
const selectedIds = ref<Set<number>>(new Set());
const loading = ref(false);
const searchQuery = ref('');
const showToast = ref(false);
const toastMessage = ref('');
const toastType = ref<'success' | 'error'>('success');

const filteredRooms = computed(() => {
  if (!searchQuery.value) return rooms.value;
  const query = searchQuery.value.toLowerCase();
  return rooms.value.filter(room =>
    room.roomName.toLowerCase().includes(query) ||
    room.roomDescription.toLowerCase().includes(query)
  );
});

const allSelected = computed({
  get: () => {
    return filteredRooms.value.length > 0 && filteredRooms.value.every(r => selectedIds.value.has(r.roomId));
  },
  set: (value: boolean) => {
    if (value) {
      filteredRooms.value.forEach(r => selectedIds.value.add(r.roomId));
    } else {
      selectedIds.value.clear();
    }
  }
});

const loadRooms = async () => {
  loading.value = true;
  try {
    const data = await roomService.getAll(true);
    rooms.value = Array.isArray(data) ? data : [];
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    console.error(error);
    rooms.value = [];
  } finally {
    loading.value = false;
  }
};

const goToEdit = (id: number) => {
  router.push(`/admin/rooms/${id}`);
};

const goToNew = () => {
  router.push('/admin/rooms/new');
};

const toggleSelection = (id: number) => {
  if (selectedIds.value.has(id)) {
    selectedIds.value.delete(id);
  } else {
    selectedIds.value.add(id);
  }
};

const deleteSelected = async () => {
  if (selectedIds.value.size === 0) return;

  if (!confirm(`Supprimer ${selectedIds.value.size} chambre(s) ?`)) return;

  try {
    await roomService.bulkDelete(Array.from(selectedIds.value));
    rooms.value = rooms.value.filter(r => !selectedIds.value.has(r.roomId));
    selectedIds.value.clear();
    showToastMessage('Supprimé', 'success');
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    console.error(error);
  }
};

const getStars = (count: number) => {
  return '⭐'.repeat(count);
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
  loadRooms();
});
</script>

<template>
  <div class="min-h-[calc(100vh-4rem)] bg-slate-50/60">
    <div class="max-w-7xl mx-auto px-4 py-6 space-y-4">
      <div class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-5 py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
        <div>
          <p class="text-[11px] font-semibold tracking-[0.3em] uppercase text-blue-600 mb-1">Administration</p>
          <h1 class="text-2xl sm:text-3xl font-bold text-gray-900">Gestion des chambres</h1>
          <p class="text-xs sm:text-sm text-gray-500 mt-1">
            Créez, modifiez et fermez les chambres disponibles à la réservation.
          </p>
        </div>
        <div class="flex flex-wrap items-center gap-2 sm:justify-end">
          <div class="inline-flex items-center gap-2 rounded-full bg-blue-50 border border-blue-100 px-3 py-1">
            <span class="w-2 h-2 rounded-full bg-emerald-500"></span>
            <span class="text-xs font-medium text-blue-800">
              {{ rooms.length }} chambre{{ rooms.length > 1 ? 's' : '' }}
            </span>
          </div>
        </div>
      </div>

      <div>
        <div class="flex flex-wrap gap-3 items-center justify-between mb-3">
          <div class="flex gap-2">
            <button
              @click="goToNew"
              class="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-blue-700 hover:shadow-md transition"
            >
              <span class="text-base leading-none">＋</span>
              Nouvelle chambre
            </button>

            <button
              v-if="selectedIds.size > 0"
              @click="deleteSelected"
              class="inline-flex items-center gap-2 rounded-lg bg-red-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-red-700 hover:shadow-md transition"
            >
              Supprimer ({{ selectedIds.size }})
            </button>
          </div>

          <div class="flex-1 min-w-[250px] max-w-md">
            <div class="relative">
              <input
                v-model="searchQuery"
                type="text"
                placeholder="Rechercher par nom ou description..."
                class="w-full pl-9 pr-4 py-2 text-sm border border-gray-200 rounded-lg bg-gray-50/70 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
              >
              <span class="absolute left-3 top-2.5 text-gray-400 text-sm">🔍</span>
            </div>
          </div>
        </div>

        <div v-if="searchQuery && filteredRooms.length" class="text-xs text-gray-500">
          {{ filteredRooms.length }} résultat{{ filteredRooms.length > 1 ? 's' : '' }}
        </div>
      </div>

      <div class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm overflow-hidden">
        <div class="overflow-x-auto">
          <table class="w-full text-sm">
            <thead class="bg-slate-50/80 border-b border-slate-200">
              <tr>
                <th class="px-4 py-3 text-left w-12">
                  <input
                    type="checkbox"
                    v-model="allSelected"
                    class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                    :disabled="filteredRooms.length === 0"
                  >
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">ID</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Nom</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Prix</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Capacité</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Étoiles</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Statut</th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Actions</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100 bg-white/80">
              <tr v-if="loading">
                <td colspan="8" class="px-4 py-8 text-center text-gray-500">
                  <div class="flex items-center justify-center gap-2">
                    <div class="animate-spin rounded-full h-6 w-6 border-b-2 border-blue-600"></div>
                    Chargement...
                  </div>
                </td>
              </tr>
              <tr v-else-if="filteredRooms.length === 0">
                <td colspan="8" class="px-4 py-8 text-center text-gray-500 text-sm">
                  {{ searchQuery ? 'Aucun résultat trouvé' : 'Aucune chambre' }}
                </td>
              </tr>
              <tr
                v-else
                v-for="room in filteredRooms"
                :key="room.roomId"
                class="hover:bg-blue-50/40 transition cursor-pointer"
                @click="goToEdit(room.roomId)"
              >
                <td class="px-4 py-3" @click.stop>
                  <input
                    type="checkbox"
                    :checked="selectedIds.has(room.roomId)"
                    @change="toggleSelection(room.roomId)"
                    class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  >
                </td>
                <td class="px-4 py-3 text-xs text-gray-500">{{ room.roomId }}</td>
                <td class="px-4 py-3 text-sm font-medium text-gray-900">{{ room.roomName }}</td>
                <td class="px-4 py-3 text-sm text-gray-900">{{ room.roomPrice.toFixed(2) }} €</td>
                <td class="px-4 py-3 text-sm text-gray-900">{{ room.roomCapacity }} pers.</td>
                <td class="px-4 py-3 text-sm">{{ getStars(room.roomStar) }}</td>
                <td class="px-4 py-3">
                  <span
                    :class="[
                      'px-2 py-1 text-[11px] font-medium rounded-full',
                      room.roomIsOpen === undefined
                        ? 'bg-gray-100 text-gray-600'
                        : room.roomIsOpen
                        ? 'bg-emerald-50 text-emerald-700 border border-emerald-100'
                        : 'bg-rose-50 text-rose-700 border border-rose-100'
                    ]"
                  >
                    {{ room.roomIsOpen === undefined ? 'Inconnu' : room.roomIsOpen ? 'Ouvert' : 'Fermé' }}
                  </span>
                </td>
                <td class="px-4 py-3" @click.stop>
                  <button
                    @click="goToEdit(room.roomId)"
                    class="inline-flex items-center gap-1 rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700 hover:bg-blue-100 transition"
                  >
                    Modifier
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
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
  </div>
</template>
