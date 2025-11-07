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
  <div class="p-6 max-w-7xl mx-auto">
    <div class="mb-6">
      <h1 class="text-3xl font-bold text-gray-900 mb-2">Chambres</h1>
    </div>

    <div class="bg-white rounded-lg shadow p-4 mb-4">
      <div class="flex flex-wrap gap-3 items-center justify-between mb-4">
        <div class="flex gap-2">
          <button
            @click="goToNew"
            class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 flex items-center gap-2"
          >
            <span>+</span>
            Nouvelle chambre
          </button>

          <button
            v-if="selectedIds.size > 0"
            @click="deleteSelected"
            class="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700"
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
              class="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            >
            <span class="absolute left-3 top-2.5 text-gray-400">🔍</span>
          </div>
        </div>
      </div>

      <div v-if="searchQuery && filteredRooms.length" class="text-sm text-gray-600 mb-2">
        {{ filteredRooms.length }} résultat{{ filteredRooms.length > 1 ? 's' : '' }}
      </div>
    </div>

    <div class="bg-white rounded-lg shadow overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full">
          <thead class="bg-gray-50 border-b">
            <tr>
              <th class="px-4 py-3 text-left w-12">
                <input
                  type="checkbox"
                  v-model="allSelected"
                  class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  :disabled="filteredRooms.length === 0"
                >
              </th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">ID</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Nom</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Prix</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Capacité</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Étoiles</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Statut</th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-200">
            <tr v-if="loading">
              <td colspan="8" class="px-4 py-8 text-center text-gray-500">
                <div class="flex items-center justify-center gap-2">
                  <div class="animate-spin rounded-full h-6 w-6 border-b-2 border-blue-600"></div>
                  Chargement...
                </div>
              </td>
            </tr>
            <tr v-else-if="filteredRooms.length === 0">
              <td colspan="8" class="px-4 py-8 text-center text-gray-500">
                {{ searchQuery ? 'Aucun résultat trouvé' : 'Aucune chambre' }}
              </td>
            </tr>
            <tr
              v-else
              v-for="room in filteredRooms"
              :key="room.roomId"
              class="hover:bg-gray-50 transition cursor-pointer"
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
              <td class="px-4 py-3 text-sm text-gray-900">{{ room.roomId }}</td>
              <td class="px-4 py-3 text-sm font-medium text-gray-900">{{ room.roomName }}</td>
              <td class="px-4 py-3 text-sm text-gray-900">{{ room.roomPrice.toFixed(2) }} €</td>
              <td class="px-4 py-3 text-sm text-gray-900">{{ room.roomCapacity }} pers.</td>
              <td class="px-4 py-3 text-sm">{{ getStars(room.roomStar) }}</td>
              <td class="px-4 py-3">
                <span
                  :class="[
                    'px-2 py-1 text-xs font-medium rounded-full',
                    room.roomIsOpen === undefined
                      ? 'bg-gray-100 text-gray-600'
                      : room.roomIsOpen
                      ? 'bg-green-100 text-green-800'
                      : 'bg-red-100 text-red-800'
                  ]"
                >
                  {{ room.roomIsOpen === undefined ? 'Inconnu' : room.roomIsOpen ? 'Ouvert' : 'Fermé' }}
                </span>
              </td>
              <td class="px-4 py-3" @click.stop>
                <button
                  @click="goToEdit(room.roomId)"
                  class="px-3 py-1 text-sm bg-blue-100 text-blue-700 rounded hover:bg-blue-200 transition"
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
</template>
