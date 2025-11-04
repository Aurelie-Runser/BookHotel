<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { extraService } from '@/domain/services/extraService';
import type { ExtraFormData } from '@/domain/models/extraModels';

const extras = ref<ExtraFormData[]>([]);
const selectedIds = ref<Set<number>>(new Set());
const loading = ref(false);
const saving = ref(false);
const sortColumn = ref<'extraId' | 'extraName' | 'extraDescription'>('extraId');
const sortDirection = ref<'asc' | 'desc'>('asc');
const showToast = ref(false);
const toastMessage = ref('');
const toastType = ref<'success' | 'error'>('success');
const currentPage = ref(1);
const itemsPerPage = 20;

const sortedExtras = computed(() => {
  const result = [...extras.value];

  result.sort((a, b) => {
    const aVal = a[sortColumn.value];
    const bVal = b[sortColumn.value];
    const modifier = sortDirection.value === 'asc' ? 1 : -1;
    
    if (typeof aVal === 'string' && typeof bVal === 'string') {
      return aVal.localeCompare(bVal) * modifier;
    }
    return ((aVal || 0) > (bVal || 0) ? 1 : -1) * modifier;
  });

  return result;
});

const paginatedExtras = computed(() => {
  const start = (currentPage.value - 1) * itemsPerPage;
  const end = start + itemsPerPage;
  return sortedExtras.value.slice(start, end);
});

const totalPages = computed(() => {
  return Math.ceil(sortedExtras.value.length / itemsPerPage);
});

const hasNewExtra = computed(() => {
  return extras.value.some(e => e.isNew);
});

const hasModifiedExtras = computed(() => {
  return extras.value.some(e => e.isEditing && !e.isNew);
});

const allSelected = computed({
  get: () => {
    const selectableExtras = paginatedExtras.value.filter(e => !e.isNew);
    return selectableExtras.length > 0 && selectableExtras.every(e => e.extraId && selectedIds.value.has(e.extraId));
  },
  set: (value: boolean) => {
    if (value) {
      paginatedExtras.value.forEach(e => {
        if (e.extraId && !e.isNew) selectedIds.value.add(e.extraId);
      });
    } else {
      selectedIds.value.clear();
    }
  }
});

const loadExtras = async () => {
  loading.value = true;
  try {
    const data = await extraService.getAll();
    extras.value = data.map(extra => ({
      ...extra,
      isEditing: false,
      isNew: false
    }));
  } catch (error) {
    showToastMessage('Erreur lors du chargement des extras', 'error');
    console.error(error);
  } finally {
    loading.value = false;
  }
};

const addNewRow = () => {
  if (hasNewExtra.value) return;
  
  extras.value.unshift({
    extraName: '',
    extraDescription: '',
    isEditing: true,
    isNew: true
  });
};

const editRow = (extra: ExtraFormData) => {
  extra.isEditing = true;
};

const cancelEdit = (extra: ExtraFormData, index: number) => {
  if (extra.isNew) {
    extras.value.splice(index, 1);
  } else {
    loadExtras();
  }
};

const validateExtra = (extra: ExtraFormData): boolean => {
  const errors: { extraName?: string; extraDescription?: string } = {};
  
  if (!extra.extraName || extra.extraName.trim().length < 3 || extra.extraName.length > 20) {
    errors.extraName = 'Le nom doit contenir entre 3 et 20 caractères';
  }
  
  if (!extra.extraDescription || extra.extraDescription.trim().length < 5 || extra.extraDescription.length > 100) {
    errors.extraDescription = 'La description doit contenir entre 5 et 100 caractères';
  }
  
  extra.errors = errors;
  return Object.keys(errors).length === 0;
};

const saveNewExtra = async () => {
  const newExtra = extras.value.find(e => e.isNew);
  if (!newExtra) return;
  
  if (!validateExtra(newExtra)) {
    showToastMessage('Veuillez corriger les erreurs', 'error');
    return;
  }
  
  saving.value = true;
  try {
    await extraService.create({
      extraName: newExtra.extraName,
      extraDescription: newExtra.extraDescription
    });
    
    await loadExtras();
    
    showToastMessage('Extra créé', 'success');
  } catch (error) {
    showToastMessage('Erreur lors de la création', 'error');
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const saveModifications = async () => {
  const modifiedExtras = extras.value.filter(e => e.isEditing && !e.isNew && e.extraId);
  
  const allValid = modifiedExtras.every(extra => validateExtra(extra));
  if (!allValid) {
    showToastMessage('Veuillez corriger les erreurs', 'error');
    return;
  }
  
  saving.value = true;
  try {
    const updates = modifiedExtras.map(e => ({
      id: e.extraId!,
      data: {
        extraName: e.extraName,
        extraDescription: e.extraDescription
      }
    }));
    
    await extraService.bulkUpdate(updates);
    
    modifiedExtras.forEach(e => {
      e.isEditing = false;
      e.errors = undefined;
    });
    
    showToastMessage(`${updates.length} modification(s) enregistrée(s)`, 'success');
  } catch (error) {
    showToastMessage('Erreur lors de la modification', 'error');
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const deleteSelected = async () => {
  if (selectedIds.value.size === 0) return;
  
  if (!confirm(`Êtes-vous sûr de vouloir supprimer ${selectedIds.value.size} extra(s) ?`)) {
    return;
  }
  
  saving.value = true;
  try {
    await extraService.bulkDelete(Array.from(selectedIds.value));
    
    // Retirer les extras supprimés
    extras.value = extras.value.filter(e => !e.extraId || !selectedIds.value.has(e.extraId));
    selectedIds.value.clear();
    
    showToastMessage('Extras supprimés avec succès', 'success');
  } catch (error) {
    showToastMessage('Erreur lors de la suppression des extras', 'error');
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const toggleSelection = (id: number | undefined) => {
  if (!id) return;
  if (selectedIds.value.has(id)) {
    selectedIds.value.delete(id);
  } else {
    selectedIds.value.add(id);
  }
};

const sort = (column: 'extraId' | 'extraName' | 'extraDescription') => {
  if (sortColumn.value === column) {
    sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc';
  } else {
    sortColumn.value = column;
    sortDirection.value = 'asc';
  }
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
  loadExtras();
});
</script>

<template>
  <div class="p-6 max-w-7xl mx-auto">
    <div class="mb-6">
      <h1 class="text-3xl font-bold text-gray-900 mb-2">Extras</h1>
    </div>
    <div class="bg-white rounded-lg shadow p-4 mb-4 flex flex-wrap gap-3 items-center justify-between">
      <div class="flex gap-2 flex-wrap">
        <button
          @click="addNewRow"
          :disabled="loading || saving || hasNewExtra"
          class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 disabled:opacity-50 transition flex items-center gap-2"
        >
          <span class="text-xl">+</span>
          Ajouter
        </button>

        <button
          v-if="hasNewExtra"
          @click="saveNewExtra"
          :disabled="saving"
          class="px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 disabled:opacity-50 transition"
        >
          {{ saving ? 'Enregistrement...' : 'Sauvegarder' }}
        </button>

        <button
          v-if="hasModifiedExtras"
          @click="saveModifications"
          :disabled="saving"
          class="px-4 py-2 bg-orange-600 text-white rounded-lg hover:bg-orange-700 disabled:opacity-50 transition"
        >
          {{ saving ? 'Enregistrement...' : 'Valider les modifs' }}
        </button>

        <button
          v-if="selectedIds.size > 0"
          @click="deleteSelected"
          :disabled="saving"
          class="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 disabled:opacity-50 transition"
        >
          Supprimer ({{ selectedIds.size }})
        </button>
      </div>
    </div>

    <div class="bg-white rounded-lg shadow overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full">
          <thead class="bg-gray-50 border-b border-gray-200">
            <tr>
              <th class="px-4 py-3 text-left w-12">
                <input
                  type="checkbox"
                  v-model="allSelected"
                  class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  :disabled="paginatedExtras.filter(e => !e.isNew).length === 0"
                >
              </th>
              <th 
                @click="sort('extraId')"
                class="px-4 py-3 text-left text-sm font-semibold text-gray-700 cursor-pointer hover:bg-gray-100 transition"
              >
                <div class="flex items-center gap-2">
                  ID
                  <span v-if="sortColumn === 'extraId'" class="text-xs">
                    {{ sortDirection === 'asc' ? '↑' : '↓' }}
                  </span>
                </div>
              </th>
              <th 
                @click="sort('extraName')"
                class="px-4 py-3 text-left text-sm font-semibold text-gray-700 cursor-pointer hover:bg-gray-100 transition"
              >
                <div class="flex items-center gap-2">
                  Nom
                  <span v-if="sortColumn === 'extraName'" class="text-xs">
                    {{ sortDirection === 'asc' ? '↑' : '↓' }}
                  </span>
                </div>
              </th>
              <th 
                @click="sort('extraDescription')"
                class="px-4 py-3 text-left text-sm font-semibold text-gray-700 cursor-pointer hover:bg-gray-100 transition"
              >
                <div class="flex items-center gap-2">
                  Description
                  <span v-if="sortColumn === 'extraDescription'" class="text-xs">
                    {{ sortDirection === 'asc' ? '↑' : '↓' }}
                  </span>
                </div>
              </th>
              <th class="px-4 py-3 text-left text-sm font-semibold text-gray-700 w-32">
                Actions
              </th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-200">
            <tr v-if="loading">
              <td colspan="5" class="px-4 py-8 text-center text-gray-500">
                <div class="flex items-center justify-center gap-2">
                  <div class="animate-spin rounded-full h-6 w-6 border-b-2 border-blue-600"></div>
                  Chargement...
                </div>
              </td>
            </tr>
            <tr v-else-if="paginatedExtras.length === 0">
              <td colspan="5" class="px-4 py-8 text-center text-gray-500">
                Aucun extra trouvé
              </td>
            </tr>
            <tr 
              v-else
              v-for="(extra, index) in paginatedExtras" 
              :key="extra.extraId || `new-${index}`"
              :class="[
                'hover:bg-gray-50 transition',
                extra.isNew ? 'bg-blue-50' : '',
                extra.isEditing && !extra.isNew ? 'bg-orange-50' : ''
              ]"
            >
              <td class="px-4 py-3">
                <input
                  v-if="!extra.isNew"
                  type="checkbox"
                  :checked="extra.extraId ? selectedIds.has(extra.extraId) : false"
                  @change="toggleSelection(extra.extraId)"
                  class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                >
              </td>
              <td class="px-4 py-3 text-sm text-gray-900">
                {{ extra.isNew ? '-' : extra.extraId }}
              </td>
              <td class="px-4 py-3">
                <div v-if="extra.isEditing">
                  <input
                    v-model="extra.extraName"
                    type="text"
                    placeholder="Nom de l'extra"
                    class="w-full px-3 py-1.5 border rounded focus:ring-2 focus:ring-blue-500 text-sm"
                    :class="extra.errors?.extraName ? 'border-red-500' : 'border-gray-300'"
                  >
                  <p v-if="extra.errors?.extraName" class="text-xs text-red-600 mt-1">
                    {{ extra.errors.extraName }}
                  </p>
                </div>
                <div v-else class="text-sm text-gray-900">
                  {{ extra.extraName }}
                </div>
              </td>
              <td class="px-4 py-3">
                <div v-if="extra.isEditing">
                  <textarea
                    v-model="extra.extraDescription"
                    placeholder="Description de l'extra"
                    rows="2"
                    class="w-full px-3 py-1.5 border rounded focus:ring-2 focus:ring-blue-500 text-sm resize-none"
                    :class="extra.errors?.extraDescription ? 'border-red-500' : 'border-gray-300'"
                  ></textarea>
                  <p v-if="extra.errors?.extraDescription" class="text-xs text-red-600 mt-1">
                    {{ extra.errors.extraDescription }}
                  </p>
                </div>
                <div v-else class="text-sm text-gray-600">
                  {{ extra.extraDescription }}
                </div>
              </td>
              <td class="px-4 py-3">
                <div class="flex gap-2">
                  <button
                    v-if="!extra.isEditing"
                    @click="editRow(extra)"
                    class="px-3 py-1 text-sm bg-blue-100 text-blue-700 rounded hover:bg-blue-200 transition"
                  >
                    Modifier
                  </button>
                  <button
                    v-if="extra.isEditing"
                    @click="cancelEdit(extra, index)"
                    class="px-3 py-1 text-sm bg-gray-100 text-gray-700 rounded hover:bg-gray-200 transition"
                  >
                    Annuler
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div v-if="totalPages > 1" class="px-4 py-3 bg-gray-50 border-t flex items-center justify-between">
        <div class="text-sm text-gray-600">
          Page {{ currentPage }} / {{ totalPages }} ({{ sortedExtras.length }} extras)
        </div>
        <div class="flex gap-2">
          <button
            @click="currentPage--"
            :disabled="currentPage === 1"
            class="px-3 py-1 bg-white border rounded hover:bg-gray-50 disabled:opacity-50 text-sm"
          >
            Précédent
          </button>
          <button
            @click="currentPage++"
            :disabled="currentPage === totalPages"
            class="px-3 py-1 bg-white border rounded hover:bg-gray-50 disabled:opacity-50 text-sm"
          >
            Suivant
          </button>
        </div>
      </div>
    </div>

    <!-- Toast -->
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

