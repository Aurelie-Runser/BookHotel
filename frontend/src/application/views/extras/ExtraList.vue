<script setup lang="ts">
import { ref, computed, onMounted } from "vue";
import { extraService } from "@/domain/services/extraService";
import type { ExtraFormData } from "@/domain/models/extraModels";
import { extractErrorMessage, extractSuccessMessage } from "@/infrastructure/utils/errorHandler";
import ToastComp from "@/application/components/ToastComp.vue";

const extras = ref<ExtraFormData[]>([]);
const selectedIds = ref<Set<number>>(new Set());
const loading = ref(false);
const saving = ref(false);
const sortColumn = ref<"extraId" | "extraName" | "extraDescription" | "extraPrice">("extraId");
const sortDirection = ref<"asc" | "desc">("asc");
const showToast = ref(false);
const toastMessage = ref("");
const toastType = ref<"success" | "error">("success");
const currentPage = ref(1);
const itemsPerPage = 20;

const sortedExtras = computed(() => {
  const result = [...extras.value];

  result.sort((a, b) => {
    const aVal = a[sortColumn.value];
    const bVal = b[sortColumn.value];
    const modifier = sortDirection.value === "asc" ? 1 : -1;

    if (typeof aVal === "string" && typeof bVal === "string") {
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
  return extras.value.some((e) => e.isNew);
});

const hasModifiedExtras = computed(() => {
  return extras.value.some((e) => e.isEditing && !e.isNew);
});

const allSelected = computed({
  get: () => {
    const selectableExtras = paginatedExtras.value.filter((e) => !e.isNew);
    return (
      selectableExtras.length > 0 &&
      selectableExtras.every(
        (e) => e.extraId && selectedIds.value.has(e.extraId)
      )
    );
  },
  set: (value: boolean) => {
    if (value) {
      paginatedExtras.value.forEach((e) => {
        if (e.extraId && !e.isNew) selectedIds.value.add(e.extraId);
      });
    } else {
      selectedIds.value.clear();
    }
  },
});

const loadExtras = async () => {
  loading.value = true;
  try {
    const data = await extraService.getAll();
    const extrasArray = Array.isArray(data) ? data : [];
    extras.value = extrasArray.map((extra) => ({
      ...extra,
      isEditing: false,
      isNew: false,
    }));
  } catch (error) {
    showToastMessage(extractErrorMessage(error), "error");
    console.error(error);
  } finally {
    loading.value = false;
  }
};

const addNewRow = () => {
  if (hasNewExtra.value) return;

  extras.value.unshift({
    extraName: "",
    extraDescription: "",
    extraPrice: 0.01,
    isEditing: true,
    isNew: true,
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
  const errors: { extraName?: string; extraDescription?: string; extraPrice?: string } = {};

  if (
    !extra.extraName ||
    extra.extraName.trim().length < 3 ||
    extra.extraName.length > 50
  ) {
    errors.extraName = "Le nom doit contenir entre 3 et 50 caractères";
  }

  if (
    !extra.extraDescription ||
    extra.extraDescription.trim().length < 5 ||
    extra.extraDescription.length > 100
  ) {
    errors.extraDescription =
      "La description doit contenir entre 5 et 100 caractères";
  }

  if (!extra.extraPrice || extra.extraPrice < 0.01) {
    errors.extraPrice = "Le prix doit être supérieur à 0";
  }

  extra.errors = errors;
  return Object.keys(errors).length === 0;
};

const saveNewExtra = async () => {
  const newExtra = extras.value.find((e) => e.isNew);
  if (!newExtra) return;

  if (!validateExtra(newExtra)) {
    showToastMessage("Veuillez corriger les erreurs", "error");
    return;
  }

  saving.value = true;
  try {
    const response = await extraService.create({
      extraName: newExtra.extraName,
      extraDescription: newExtra.extraDescription,
      extraPrice: newExtra.extraPrice || 0.01,
    });

    await loadExtras();
    showToastMessage(extractSuccessMessage(response), "success");
  } catch (error) {
    showToastMessage(extractErrorMessage(error), "error");
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const saveModifications = async () => {
  const modifiedExtras = extras.value.filter(
    (e) => e.isEditing && !e.isNew && e.extraId
  );

  if (modifiedExtras.length === 0) {
    showToastMessage("Aucune modification à enregistrer", "error");
    return;
  }

  const allValid = modifiedExtras.every((extra) => validateExtra(extra));
  if (!allValid) {
    showToastMessage("Veuillez corriger les erreurs", "error");
    return;
  }

  saving.value = true;
  try {
    const batchUpdates = modifiedExtras.map((e) => ({
      extraId: e.extraId!,
      extraName: e.extraName,
      extraDescription: e.extraDescription,
      extraPrice: e.extraPrice || 0.01,
    }));

    await extraService.updateExtrasBatch(batchUpdates);

    modifiedExtras.forEach((e) => {
      e.isEditing = false;
      e.errors = undefined;
    });

    showToastMessage(`${batchUpdates.length} extra(s) mis à jour avec succès`, "success");
  } catch (error) {
    showToastMessage(extractErrorMessage(error), "error");
    console.error(error);
  } finally {
    saving.value = false;
  }
};

const deleteSelected = async () => {
  if (selectedIds.value.size === 0) return;

  if (
    !confirm(
      `Êtes-vous sûr de vouloir supprimer ${selectedIds.value.size} extra(s) ?`
    )
  ) {
    return;
  }

  saving.value = true;
  try {
    await extraService.bulkDelete(Array.from(selectedIds.value));

    // Retirer les extras supprimés
    extras.value = extras.value.filter(
      (e) => !e.extraId || !selectedIds.value.has(e.extraId)
    );
    selectedIds.value.clear();

    showToastMessage("Extras supprimés", "success");
  } catch (error) {
    showToastMessage(extractErrorMessage(error), "error");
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

const sort = (column: "extraId" | "extraName" | "extraDescription" | "extraPrice") => {
  if (sortColumn.value === column) {
    sortDirection.value = sortDirection.value === "asc" ? "desc" : "asc";
  } else {
    sortColumn.value = column;
    sortDirection.value = "asc";
  }
};

const showToastMessage = (message: string, type: "success" | "error") => {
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
  <main class="min-h-[calc(100vh-4rem)] bg-slate-50/60">
    <div class="max-w-7xl mx-auto px-4 py-6 space-y-4">
      <div class="bg-white/90 backdrop-blur rounded-2xl border border-white/60 shadow-sm px-5 py-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
        <div>
          <p class="text-[11px] font-semibold tracking-[0.3em] uppercase text-blue-600 mb-1">Administration</p>
          <h1 class="text-2xl sm:text-3xl font-bold text-gray-900">Gestion des extras</h1>
          <p class="text-xs sm:text-sm text-gray-500 mt-1">
            Gérez les services additionnels proposés lors de la réservation.
          </p>
        </div>
        <div class="flex flex-wrap items-center gap-2 sm:justify-end">
          <div class="inline-flex items-center gap-2 rounded-full bg-blue-50 border border-blue-100 px-3 py-1">
            <span class="w-2 h-2 rounded-full bg-emerald-500"></span>
            <span class="text-xs font-medium text-blue-800">
              {{ sortedExtras.length }} extra{{ sortedExtras.length > 1 ? 's' : '' }}
            </span>
          </div>
        </div>
      </div>

      <div>
        <div class="flex flex-wrap gap-3 items-center justify-between mb-1">
          <div class="flex gap-2 flex-wrap">
            <button
              @click="addNewRow"
              :disabled="loading || saving || hasNewExtra"
              class="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-blue-700 hover:shadow-md transition disabled:opacity-60 disabled:cursor-not-allowed"
            >
              <span class="text-base leading-none">＋</span>
              Ajouter un extra
            </button>

            <button
              v-if="hasNewExtra"
              @click="saveNewExtra"
              :disabled="saving"
              class="inline-flex items-center gap-2 rounded-lg bg-emerald-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-emerald-700 hover:shadow-md transition disabled:opacity-60 disabled:cursor-not-allowed"
            >
              {{ saving ? "Enregistrement..." : "Sauvegarder" }}
            </button>

            <button
              v-if="hasModifiedExtras"
              @click="saveModifications"
              :disabled="saving"
              class="inline-flex items-center gap-2 rounded-lg bg-amber-500 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-amber-600 hover:shadow-md transition disabled:opacity-60 disabled:cursor-not-allowed"
            >
              {{ saving ? "Enregistrement..." : "Valider les modifs" }}
            </button>

            <button
              v-if="selectedIds.size > 0"
              @click="deleteSelected"
              :disabled="saving"
              class="inline-flex items-center gap-2 rounded-lg bg-red-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-red-700 hover:shadow-md transition disabled:opacity-60 disabled:cursor-not-allowed"
            >
              Supprimer ({{ selectedIds.size }})
            </button>
          </div>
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
                    :disabled="paginatedExtras.filter((e) => !e.isNew).length === 0"
                  >
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600 cursor-pointer" @click="sort('extraId')">
                  ID
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600 cursor-pointer" @click="sort('extraName')">
                  Nom
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600 cursor-pointer" @click="sort('extraDescription')">
                  Description
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600 cursor-pointer w-32" @click="sort('extraPrice')">
                  Prix (€)
                </th>
                <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600 w-40">
                  Actions
                </th>
              </tr>
            </thead>

            <tbody class="divide-y divide-slate-100 bg-white/80">
              <tr v-if="loading">
                <td colspan="6" class="px-4 py-8 text-center text-gray-500">
                  <div class="flex items-center justify-center gap-2">
                    <div class="animate-spin rounded-full h-6 w-6 border-b-2 border-blue-600"></div>
                    Chargement...
                  </div>
                </td>
              </tr>

              <tr v-else-if="paginatedExtras.length === 0">
                <td colspan="6" class="px-4 py-8 text-center text-gray-500 text-sm">
                  Aucun extra à afficher
                </td>
              </tr>

              <tr
                v-else
                v-for="(extra, index) in paginatedExtras"
                :key="extra.extraId || `new-${index}`"
                :class="[
                  'hover:bg-blue-50/30 transition',
                  extra.isNew ? 'bg-blue-50/40' : '',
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

                <td class="px-4 py-3 text-xs text-gray-500">
                  {{ extra.isNew ? "-" : extra.extraId }}
                </td>

                <td class="px-4 py-3 align-top">
                  <div v-if="extra.isEditing" class="space-y-1">
                    <input
                      v-model="extra.extraName"
                      type="text"
                      placeholder="Nom de l'extra"
                      minlength="3"
                      maxlength="50"
                      :class="[
                        'w-full px-3 py-2 rounded-lg border text-sm focus:outline-none focus:ring-2 focus:ring-blue-500',
                        extra.errors?.extraName ? 'border-red-500' : 'border-gray-200'
                      ]"
                    >
                    <p v-if="extra.errors?.extraName" class="text-xs text-red-600">
                      {{ extra.errors.extraName }}
                    </p>
                  </div>
                  <div v-else class="text-sm font-medium text-gray-900">
                    {{ extra.extraName }}
                  </div>
                </td>

                <td class="px-4 py-3 align-top">
                  <div v-if="extra.isEditing" class="space-y-1">
                    <textarea
                      v-model="extra.extraDescription"
                      rows="2"
                      minlength="5"
                      maxlength="100"
                      placeholder="Description"
                      :class="[
                        'w-full px-3 py-2 rounded-lg border text-sm focus:outline-none focus:ring-2 focus:ring-blue-500',
                        extra.errors?.extraDescription ? 'border-red-500' : 'border-gray-200'
                      ]"
                    />
                    <p v-if="extra.errors?.extraDescription" class="text-xs text-red-600">
                      {{ extra.errors.extraDescription }}
                    </p>
                  </div>
                  <div v-else class="text-sm text-gray-600">
                    {{ extra.extraDescription }}
                  </div>
                </td>

                <td class="px-4 py-3 align-top">
                  <div v-if="extra.isEditing" class="space-y-1">
                    <input
                      v-model.number="extra.extraPrice"
                      type="number"
                      step="0.01"
                      min="0.01"
                      placeholder="Prix"
                      :class="[
                        'w-full px-3 py-2 rounded-lg border text-sm focus:outline-none focus:ring-2 focus:ring-blue-500',
                        extra.errors?.extraPrice ? 'border-red-500' : 'border-gray-200'
                      ]"
                    >
                    <p v-if="extra.errors?.extraPrice" class="text-xs text-red-600">
                      {{ extra.errors.extraPrice }}
                    </p>
                  </div>
                  <div v-else class="text-sm text-gray-900">
                    {{ extra.extraPrice?.toFixed(2) }} €
                  </div>
                </td>

                <td class="px-4 py-3">
                  <div class="flex flex-wrap gap-2">
                    <button
                      v-if="!extra.isEditing"
                      @click="editRow(extra)"
                      class="inline-flex items-center rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700 hover:bg-blue-100 transition"
                    >
                      Modifier
                    </button>
                    <button
                      v-if="extra.isEditing"
                      @click="cancelEdit(extra, index)"
                      class="inline-flex items-center rounded-full bg-slate-100 px-3 py-1 text-xs font-medium text-slate-700 hover:bg-slate-200 transition"
                    >
                      Annuler
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <div v-if="totalPages > 1" class="flex items-center justify-between px-4 py-3 border-t border-slate-100 bg-slate-50/80">
          <div class="text-xs text-gray-600">
            Page {{ currentPage }} / {{ totalPages }} ({{ sortedExtras.length }} extras)
          </div>
          <div class="flex gap-2">
            <button
              @click="currentPage--"
              :disabled="currentPage === 1"
              class="px-3 py-1.5 text-xs rounded-full border border-slate-200 bg-white text-slate-700 hover:bg-slate-100 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              Précédent
            </button>
            <button
              @click="currentPage++"
              :disabled="currentPage === totalPages"
              class="px-3 py-1.5 text-xs rounded-full border border-slate-200 bg-white text-slate-700 hover:bg-slate-100 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              Suivant
            </button>
          </div>
        </div>
      </div>

      <ToastComp
        :show="showToast"
        :message="toastMessage"
        :type="toastType"
        @close="showToast = false"
      />
    </div>
  </main>
</template>
