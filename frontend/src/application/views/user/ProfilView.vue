<script setup lang="ts">
import { onMounted, ref, toRaw, computed, nextTick } from "vue";
import { useRouter } from "vue-router";
import type { UserUpdateDto } from "@/domain/models/userModels";
import {
  GetProfil,
  UpdateUser,
  DeleteUser,
} from "@/domain/services/userService";
import { useAuth } from "@/application/composables/useAuth.ts";
import { bookingService } from "@/domain/services/bookingService";
import type { BookingListItem, BookingDetail, BookingUpdateDto } from "@/domain/models/bookingModels";
import { extractErrorMessage } from "@/infrastructure/utils/errorHandler";
import { extraService } from "@/domain/services/extraService";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";
import UserForm from "@/application/components/UserForm.vue";
import ToastComp from "@/application/components/ToastComp.vue";

const router = useRouter();

const { logout } = useAuth();

const originalUser = ref<UserUpdateDto>({
  userLastname: "",
  userFirstname: "",
  userEmail: "",
});

const user = ref<UserUpdateDto>({
  userLastname: "",
  userFirstname: "",
  userEmail: "",
});

const loading = ref<boolean>(false);
const bookings = ref<BookingListItem[]>([]);
const activeTab = ref<'profil' | 'supprimer'>('profil');
const editingBookingId = ref<number | null>(null);
const bookingDetail = ref<BookingDetail | null>(null);
const extras = ref<Array<{ extraId: number; extraName: string; extraDescription: string }>>([]);
const editingExtras = ref<number[]>([]);
const loadingEdit = ref<boolean>(false);
const searchRoom = ref<string>('');
const extrasCountFilter = ref<'all' | 'none' | 'one' | 'twoPlus'>('all');
const sortOrder = ref<'recent' | 'oldest'>('recent');

const editPanelTitle = ref()
const lastFocusedButton = ref<HTMLElement | null>(null)

const formatDate = (s: string) => {
  try {
    return new Date(`${s}T00:00:00`).toLocaleDateString('fr-FR');
  } catch {
    return s;
  }
};

onMounted(async () => {
  loading.value = true;

  try {
    const response = await GetProfil();
    user.value = {
      ...response,
      userPassword: undefined,
    };
    originalUser.value = structuredClone(toRaw(user.value));
    try {
      bookings.value = await bookingService.getByUser();
    } catch {
      bookings.value = [];
    }
  } catch (error: any) {
    showToastMessage(
      "Échec de la récupération de votre profil. Vous allez être redirigé sur la page de connexion.",
      "error"
    );
    setTimeout(function () {
      logout(router);
    }, 5000);
  }
  loading.value = false;
});

const updateForm = async () => {
  const original = JSON.stringify(toRaw(originalUser.value));
  const current = JSON.stringify(toRaw(user.value));

  if (original !== current) {
    loading.value = true;

    try {
      if (user.value?.userPassword?.length == 0)
        user.value.userPassword = undefined;
      
      await UpdateUser(toRaw(user.value));
      showToastMessage("Compte bien mis à jour", "success");
      
      user.value.userPassword = undefined;
      originalUser.value = structuredClone(toRaw(user.value));
    } catch (err: any) {
      showToastMessage("Échec de la modification.", "error");
    }

    loading.value = false;
  } else {
    showToastMessage("Rien à modifier.", "error");
  }
};

const deleteForm = async () => {
  if (confirm(`Êtes-vous sûr de vouloir supprimer votre compte ?`)) {
    try {
      await DeleteUser();
      logout(router);
    } catch (err: any) {
      showToastMessage("Échec de la suppression de votre compte.", "error");
    }
  }
};

const deleteBooking = async (bookingId: number) => {
  try {
    await bookingService.delete(bookingId);
    showToastMessage('Réservation supprimée avec succès', 'success');
    // Rafraîchir la liste des réservations
    bookings.value = await bookingService.getByUser();
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
  }
}

const startEdit = async (bookingId: number, event?: MouseEvent) => {
  loadingEdit.value = true;
  
  if (event?.currentTarget) {
    lastFocusedButton.value = event.currentTarget as HTMLElement;
  }

  try {
    editingBookingId.value = bookingId;
    bookingDetail.value = await bookingService.getById(bookingId);

    const allExtras = await extraService.getAll();
    extras.value = (allExtras || []).map(e => ({
      extraId: e.extraId,
      extraName: e.extraName,
      extraDescription: e.extraDescription
    }));
    
    const current = (bookingDetail.value.bookingExtras || [])
      .map(e => e.extraId!)
      .filter((id): id is number => typeof id === 'number');
    editingExtras.value = current;

    await nextTick()
    editPanelTitle.value?.focus()

  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
    editingBookingId.value = null;
    bookingDetail.value = null;

  } finally {
    loadingEdit.value = false;
  }
};

const cancelEdit = async () => {
  editingBookingId.value = null;
  bookingDetail.value = null;
  editingExtras.value = [];

  await nextTick()
  lastFocusedButton.value?.focus()
};

const saveEdit = async () => {
  if (!editingBookingId.value) return;
  loadingEdit.value = true;
  try {
    const payload: BookingUpdateDto = {
      bookingId: editingBookingId.value,
      extrasId: editingExtras.value.length ? editingExtras.value : null
    };
    await bookingService.update(payload);
    showToastMessage('Réservation mise à jour', 'success');
    bookings.value = await bookingService.getByUser();
    cancelEdit();
  } catch (error) {
    showToastMessage(extractErrorMessage(error), 'error');
  } finally {
    loadingEdit.value = false;
  }
};

const canDelete = (b: BookingListItem) => {
  // Suppression autorisée uniquement si la date de début est > aujourd'hui + 2 jours (règle J-2)
  try {
    const start = new Date(`${b.bookingStartDate}T00:00:00`);
    const limit = new Date();
    limit.setDate(limit.getDate() + 2);
    return start.getTime() > limit.getTime();
  } catch {
    return true;
  }
};

const dateValue = (s: string) => {
  try {
    return new Date(`${s}T00:00:00`).getTime();
  } catch {
    return 0;
  }
};

const displayedBookings = computed(() => {
  let arr = [...bookings.value];
  const q = searchRoom.value.trim().toLowerCase();
  if (q) {
    arr = arr.filter(b => (b.bookingRoomName || '').toLowerCase().includes(q));
  }
  switch (extrasCountFilter.value) {
    case 'none':
      arr = arr.filter(b => b.bookingExtrasNbr === 0);
      break;
    case 'one':
      arr = arr.filter(b => b.bookingExtrasNbr === 1);
      break;
    case 'twoPlus':
      arr = arr.filter(b => b.bookingExtrasNbr >= 2);
      break;
    default:
      break;
  }
  arr.sort((a, b) => dateValue(a.bookingStartDate) - dateValue(b.bookingStartDate));
  if (sortOrder.value === 'recent') arr.reverse();
  return arr;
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
  <main>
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
            <span aria-current="page" class="text-gray-600">
              Mon Profil
            </span>
          </li>
        </ol>
      </nav>

    <LoadIcon v-if="loading" />

    <div v-else-if="user" id="main">
      <div class="flex flex-col md:flex-row gap-6 items-start">

        <!-- Colonne gauche: formulaire + actions -->
        <section v-if="!editingBookingId" class="w-full md:w-[30%] space-y-4">
          <div class="flex border-b">
            <button
              role="tab"
              :aria-selected="activeTab === 'profil'"
              aria-controls="panel-profil"
              id="tab-profil"
              class="px-3 py-2 text-sm"
              :class="activeTab === 'profil' ? 'border-b-2 border-blue-600 text-blue-700' : 'text-gray-600'"
              @click="activeTab = 'profil'"
            >
              Profil
            </button>
            <button
              role="tab"
              :aria-selected="activeTab === 'supprimer'"
              aria-controls="panel-danger-zone"
              id="tab-danger-zone"
              class="px-3 py-2 text-sm"
              :class="activeTab === 'supprimer' ? 'border-b-2 border-red-600 text-red-700' : 'text-gray-600'"
              @click="activeTab = 'supprimer'"
            >
              Suppression du compte
            </button>
          </div>

          <div v-if="activeTab === 'profil'" role="tabpanel" id="panel-profil" aria-labelledby="tab-profil" class="space-y-4">
            <UserForm
              v-model="user"
              submitText="Modifier mon compte"
              :loading="loading"
              @submit="updateForm"
            />
            <div class="w-full">
              <button
                type="button"
                class="btn btn-black w-full flex items-center justify-center gap-2 text-sm py-2"
                @click="logout(router)"
              >
                <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="text-white w-4 h-4" viewBox="0 0 24 24"><path fill="currentColor" d="M5 21q-.825 0-1.412-.587T3 19V5q0-.825.588-1.412T5 3h7v2H5v14h7v2zm11-4l-1.375-1.45l2.55-2.55H9v-2h8.175l-2.55-2.55L16 7l5 5z"/></svg>
                Déconnecter
              </button>
            </div>
          </div>

          <div v-else role="tabpanel" id="panel-danger-zone" aria-labelledby="tab-danger-zone" class="space-y-3">
            <h2 class="text-sm font-semibold text-red-600 uppercase tracking-wide">Zone de danger</h2>
            <p class="text-sm text-gray-500">La suppression de votre compte est définitive et irréversible.</p>

            <button type="button" class="btn btn-red w-full text-sm py-2 text-white flex items-center justify-center gap-2" @click="deleteForm">
              <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="text-white w-4 h-4" viewBox="0 0 24 24"><path fill="currentColor" d="m9.4 16.5l2.6-2.6l2.6 2.6l1.4-1.4l-2.6-2.6L16 9.9l-1.4-1.4l-2.6 2.6l-2.6-2.6L8 9.9l2.6 2.6L8 15.1zM7 21q-.825 0-1.412-.587T5 19V6H4V4h5V3h6v1h5v2h-1v13q0 .825-.587 1.413T17 21zM17 6H7v13h10zM7 6v13z"/></svg>
              Oui, poursuivre la suppression
            </button>

          </div>
        </section>

        <!-- Colonne droite: réservations -->
        <section :class="editingBookingId ? 'w-full md:w-[65%]' : 'w-full md:w-[70%]'">
          <div class="bg-white rounded-lg shadow overflow-hidden">

            <div class="flex justify-between items-center gap-4 border-b px-4 py-3">
              <div>
                <h2 class="text-sm font-semibold text-gray-900">Mes réservations</h2>
                <p class="text-sm text-gray-500">Historique de vos bookings</p>
              </div>

              <button type="button" class="btn btn-red text-sm py-1 px-2 flex items-center gap-1">
                <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" width="16" height="16" class="text-white" viewBox="0 0 24 24"><path fill="currentColor" d="M6 7h12l-1 12H7zm2-4h8l1 2H7z"/></svg>
                Supprimer toutes mes réservations
              </button>
            </div>
            
            <div class="p-4">
              <div class="mb-3 grid grid-cols-1 md:grid-cols-3 gap-2">
                <div>
                  <label for="search-room" class="sr-only">Rechercher une chambre</label>
                  <input id="search-room" v-model="searchRoom" type="text" placeholder="Rechercher une chambre" class="w-full text-sm border rounded px-2 py-1" />
                </div>
                <div>
                  <label for="filter-extras" class="sr-only">Filtrer par extras</label>
                  <select id="filter-extras" v-model="extrasCountFilter" class="w-full text-sm border rounded px-2 py-1">
                    <option value="all">Tous</option>
                    <option value="none">Aucun</option>
                    <option value="one">1 extra</option>
                    <option value="twoPlus">2+ extras</option>
                  </select>
                </div>
                <div>
                  <label for="sort-order" class="sr-only">Ordre</label>
                  <select id="sort-order" v-model="sortOrder" class="w-full text-sm border rounded px-2 py-1">
                    <option value="recent">Récentes d'abord</option>
                    <option value="oldest">Anciennes d'abord</option>
                  </select>
                </div>
              </div>

              <div v-if="!displayedBookings.length" class="text-sm text-gray-500">Aucune réservation pour le moment.</div>

              <ul v-else class="divide-y">
                <li v-for="b in displayedBookings" :key="b.bookingId" class="py-3 flex items-start justify-between gap-4">
                  <article class="space-y-1">
                    <h3 class="text-sm font-semibold text-gray-900">
                      {{ b.bookingRoomName || 'Chambre' }}
                    </h3>

                    <p class="text-sm text-gray-600">
                      Du {{ formatDate(b.bookingStartDate) }} au {{ formatDate(b.bookingEndDate) }}
                    </p>

                    <p v-if="b.bookingExtrasNbr === 0" class="text-sm text-gray-500 italic">Aucun extra</p>
                    <p v-else class="inline-flex items-center px-2 py-1 text-sm rounded-full bg-yellow-100 text-yellow-700">
                      {{ b.bookingExtrasNbr }} {{ b.bookingExtrasNbr <= 1 ? 'extra' : 'extras' }}
                    </p>
                  </article>

                  <div class="shrink-0">
                    <div class="flex justify-end gap-2 mt-2">
                      <button
                        type="button"
                        :disabled="!canDelete(b)"
                        aria-controls="panel-mise-a-jour-reservation"
                        class="btn btn-invert text-sm py-1 px-2 flex items-center gap-1"
                        :class="canDelete(b) ? '' : 'border-gray-600 text-gray-700 cursor-not-allowed'"
                        aria-describedby="update-booking-help"
                        @click="startEdit(b.bookingId, $event)">
                        <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" width="16" height="16" class="text-blue-700" viewBox="0 0 24 24"><path fill="currentColor" d="M3 17.25V21h3.75l11.06-11.06l-3.75-3.75zM20.71 7.04a.996.996 0 0 0 0-1.41L18.37 3.29a.996.996 0 0 0-1.41 0l-1.83 1.83l3.75 3.75z"/></svg>
                        Modifier
                      </button>
                      <p id="update-booking-help" class="sr-only">
                        La modification d'une réservation n'est possible jusqu'à 2 jours avant qu'elle ne commence.
                      </p>

                      <button
                        @click="deleteBooking(b.bookingId)"
                        type="button"
                        id="delete-booking"
                        :disabled="!canDelete(b)"
                        class="btn border text-sm py-1 px-2 flex items-center gap-1"
                        :class="canDelete(b) ? 'border-red-600 text-red-600 hover:bg-red-100' : 'border-gray-600 text-gray-700 cursor-not-allowed'"
                        aria-describedby="delete-booking-help"
                      >
                        <svg aria-hidden="true" focusable="false" xmlns="http://www.w3.org/2000/svg" width="16" height="16" class="text-red-600" viewBox="0 0 24 24"><path fill="currentColor" d="M6 7h12l-1 12H7zm2-4h8l1 2H7z"/></svg>
                        Supprimer
                      </button>
                      <p id="delete-booking-help" class="sr-only">
                        La suppression d'une réservation n'est possible que jusqu'à 2 jours avant qu'elle ne commence.
                      </p>
                    </div>
                  </div>
                </li>
              </ul>
            </div>
          </div>
        </section>

        <!-- Panneau édition à droite de la liste -->
        <section v-if="editingBookingId" id="panel-mise-a-jour-reservation" aria-live="polite" aria-labelledby="edit-panel-title" class="w-full md:w-[35%]">
          <div class="bg-white rounded-lg shadow overflow-hidden">

            <div class="px-4 py-3 border-b flex items-center justify-between">
              <div>
                <h3 ref="editPanelTitle" tabindex="-1" id="edit-panel-title" class="text-sm font-semibold text-gray-900">Modifier la réservation</h3>
                <p class="text-sm text-gray-500">Extras et options</p>
              </div>

              <button
                type="button"
                class="btn btn-invert text-sm py-1 px-2"
                aria-label="Fermer le panneau de modification de réservation sans enregistrer"
                aria-controls="panel-mise-a-jour-reservation"
                @click="cancelEdit">Annuler</button>
            </div>
            
            <div class="p-4">
              <LoadIcon v-if="loadingEdit" />
              <div v-else-if="bookingDetail">

                <div class="mb-3">
                  <p class="text-sm text-gray-600">
                    Chambre: <span class="font-medium text-gray-900">{{ bookingDetail.bookingRoomName }}</span>
                  </p>
                  <p class="text-sm text-gray-600">
                    Du {{ formatDate(bookingDetail.bookingStartDate) }} au {{ formatDate(bookingDetail.bookingEndDate) }}
                  </p>
                </div>
                
                <fieldset>
                  <legend class="block mb-2 text-sm font-medium text-gray-700">Extras</legend>

                  <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
                    <label v-for="ex in extras" :key="ex.extraId" class="flex items-start gap-2 cursor-pointer border rounded-md p-2 hover:bg-gray-50">
                      <input type="checkbox" :value="ex.extraId" v-model="editingExtras" class="mt-1 w-4 h-4 text-blue-600 rounded border-gray-300" />
                      <div>
                        <p class="text-sm font-medium text-gray-800">{{ ex.extraName }}</p>
                        <p class="text-sm text-gray-500">{{ ex.extraDescription }}</p>
                      </div>
                    </label>
                  </div>
                </fieldset>

                <div class="flex justify-end gap-2 mt-4">
                  <button type="button" class="btn bg-green-600 text-white text-sm py-1 px-2" @click="saveEdit">Enregistrer</button>
                </div>
              </div>
              <p v-else role="alert" class="text-sm text-red-500">Impossible de charger la réservation.</p>
            </div>
          </div>
        </section>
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
