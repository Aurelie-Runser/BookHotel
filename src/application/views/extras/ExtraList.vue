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
const sortColumn = ref<"extraId" | "extraName" | "extraDescription">("extraId");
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
  const errors: { extraName?: string; extraDescription?: string } = {};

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

const sort = (column: "extraId" | "extraName" | "extraDescription") => {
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
  <main>
    <h1 class="title">Extras</h1>

    <div
      class="bg-white rounded-lg shadow p-4 mb-4 flex flex-wrap gap-3 items-center justify-between"
    >
      <div class="flex gap-2 flex-wrap">
        <button
          @click="addNewRow"
          :disabled="loading || saving || hasNewExtra"
          class="btn btn-neutral flex items-center gap-2"
        >
          <span class="text-xl">+</span>
          Ajouter
        </button>

        <button
          v-if="hasNewExtra"
          @click="saveNewExtra"
          :disabled="saving"
          class="btn btn-green"
        >
          {{ saving ? "Enregistrement..." : "Sauvegarder" }}
        </button>

        <button
          v-if="hasModifiedExtras"
          @click="saveModifications"
          :disabled="saving"
          class="btn btn-orange"
        >
          {{ saving ? "Enregistrement..." : "Valider les modifs" }}
        </button>

        <button
          v-if="selectedIds.size > 0"
          @click="deleteSelected"
          :disabled="saving"
          class="btn btn-red"
        >
          Supprimer ({{ selectedIds.size }})
        </button>
      </div>
    </div>

    <div class="table-container">
      <div class="table-wrapper">
        <table class="table-base">
          <thead class="table-head">
            <tr>
              <th class="w-12">
                <input
                  type="checkbox"
                  v-model="allSelected"
                  class="table-checkbox"
                  :disabled="
                    paginatedExtras.filter((e) => !e.isNew).length === 0
                  "
                />
              </th>
              <th @click="sort('extraId')">ID</th>
              <th @click="sort('extraName')">Nom</th>
              <th @click="sort('extraDescription')">Description</th>
              <th class="w-32">Actions</th>
            </tr>
          </thead>

          <tbody class="table-body">
            <tr
              v-for="(extra, index) in paginatedExtras"
              :key="extra.extraId || `new-${index}`"
              :class="[
                'table-row',
                extra.isNew ? 'table-row--new' : '',
                extra.isEditing && !extra.isNew ? 'table-row--editing' : '',
              ]"
            >
              <td class="table-cell">
                <input
                  v-if="!extra.isNew"
                  type="checkbox"
                  :checked="
                    extra.extraId ? selectedIds.has(extra.extraId) : false
                  "
                  @change="toggleSelection(extra.extraId)"
                  class="table-checkbox"
                />
              </td>

              <td class="table-cell table-text">
                {{ extra.isNew ? "-" : extra.extraId }}
              </td>

              <td class="table-cell">
                <div v-if="extra.isEditing">
                  <input
                    v-model="extra.extraName"
                    type="text"
                    placeholder="Nom de l'extra"
                    minlength="3"
                    maxlength="50"
                    :class="
                      extra.errors?.extraName
                        ? 'border-red-500'
                        : 'border-gray-300'
                    "
                  />
                  <p v-if="extra.errors?.extraName" class="table-error-text">
                    {{ extra.errors.extraName }}
                  </p>
                </div>
                <div v-else class="table-text">
                  {{ extra.extraName }}
                </div>
              </td>

              <td class="table-cell">
                <div v-if="extra.isEditing">
                  <textarea
                    v-model="extra.extraDescription"
                    rows="2"
                    minlength="5"
                    maxlength="100"
                    placeholder="Description"
                    :class="
                      extra.errors?.extraDescription
                        ? 'border-red-500'
                        : 'border-gray-300'
                    "
                  />
                  <p
                    v-if="extra.errors?.extraDescription"
                    class="table-error-text"
                  >
                    {{ extra.errors.extraDescription }}
                  </p>
                </div>
                <div v-else class="table-text-secondary">
                  {{ extra.extraDescription }}
                </div>
              </td>

              <td class="table-cell">
                <div class="flex gap-2">
                  <button
                    v-if="!extra.isEditing"
                    @click="editRow(extra)"
                    class="table-button table-button--edit"
                  >
                    Modifier
                  </button>
                  <button
                    v-if="extra.isEditing"
                    @click="cancelEdit(extra, index)"
                    class="table-button table-button--cancel"
                  >
                    Annuler
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div v-if="totalPages > 1" class="table-footer">
        <div class="text-sm text-gray-600">
          Page {{ currentPage }} / {{ totalPages }} ({{
            sortedExtras.length
          }}
          extras)
        </div>
        <div class="flex gap-2">
          <button
            @click="currentPage--"
            :disabled="currentPage === 1"
            class="table-pagination-btn"
          >
            Précédent
          </button>
          <button
            @click="currentPage++"
            :disabled="currentPage === totalPages"
            class="table-pagination-btn"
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
  </main>
</template>
