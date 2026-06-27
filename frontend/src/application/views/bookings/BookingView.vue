<script setup lang="ts">
import { ref, onMounted, computed } from "vue";
import { useRoute } from "vue-router";
import CustomDatePicker from "@/application/components/CustomDatePicker.vue";
import { extraService } from "@/domain/services/extraService";
import { bookingService } from "@/domain/services/bookingService";
import { roomService } from "@/domain/services/roomService";
import type { Room } from "@/domain/models/roomModels";
import type { Extra } from "@/domain/models/extraModels";
import type { CreateBookingDto } from "@/domain/models/bookingModels";
import { extractErrorMessage } from "@/infrastructure/utils/errorHandler";

const route = useRoute();

interface PriceOverview {
  basePrice: number;
  nights: number;
  extraPrice: number;
  totalPrice: number;
}

const room = ref<Room>({} as Room);
const errorMessage = ref("");

const loadRoom = async () => {
  try {
    const data = await roomService.getById(Number(route.params.id));
    room.value = data;
  } catch (error) {
    errorMessage.value = extractErrorMessage(error);
    console.error(error);
    room.value = {} as Room;
  }
};

onMounted(() => {
  loadRoom();
});

const roomImage = computed(() => {
  return `data:image/jpeg;base64,${room.value.roomPictureUrl}`;
});

const bookingData = ref<CreateBookingDto>({
  bookingStartDate: "",
  bookingEndDate: "",
  bookingRoomId: Number(route.params.id),
  extrasId: [],
});

const extras = ref<Extra[]>([]);
const loadingExtras = ref(false);
const submitting = ref(false);
const error = ref("");

// Calculate min date (Today + 2 days)
const getMinDate = (): string => {
  const date = new Date();
  date.setDate(date.getDate() + 2);
  return date.toISOString().slice(0, 10);
};

const priceOverview = computed<PriceOverview>(() => {
  if (!areDateSelected.value)
    return {
      basePrice: 0,
      nights: 0,
      extraPrice: 0,
      totalPrice: 0,
    };

  const startDate = new Date(bookingData.value.bookingStartDate);
  const endDate = new Date(bookingData.value.bookingEndDate);
  const nights =
    (endDate.getTime() - startDate.getTime()) / (1000 * 60 * 60 * 24);

  const basePrice = room.value.roomPrice || 0;

  const extraPrice = extras.value.reduce((acc:number, extra:Extra) => {
    if (bookingData.value.extrasId.includes(extra.extraId)) {
      return acc + (extra.extraPrice || 0);
    }
    return acc;
  }, 0);

  return {
    basePrice,
    nights,
    extraPrice,
    totalPrice: basePrice * nights + extraPrice || 0,
  };
});

const minDate = ref(new Date(getMinDate()));

const dateRange = computed({
  get: () => {
    if (
      bookingData.value.bookingStartDate &&
      bookingData.value.bookingEndDate
    ) {
      return [
        new Date(bookingData.value.bookingStartDate),
        new Date(bookingData.value.bookingEndDate),
      ];
    } else if (bookingData.value.bookingStartDate) {
      return [new Date(bookingData.value.bookingStartDate), null];
    }
    return [null, null];
  },
  set: (dates: (Date | null)[]) => {
    if (dates && dates[0] && dates[1]) {
      // On formate la date en string au format YYYY-MM-DD
      const formatDate = (date: Date) => {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, "0");
        const day = String(date.getDate()).padStart(2, "0");
        return `${year}-${month}-${day}`;
      };

      bookingData.value.bookingStartDate = formatDate(dates[0]);
      bookingData.value.bookingEndDate = formatDate(dates[1]);
    } else if (dates && dates[0] && !dates[1]) {
      // Only start date selected
      //  On affiche la date de début
      const formatDate = (date: Date) => {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, "0");
        const day = String(date.getDate()).padStart(2, "0");
        return `${year}-${month}-${day}`;
      };
      bookingData.value.bookingStartDate = formatDate(dates[0]);
      bookingData.value.bookingEndDate = "";
    } else {
      bookingData.value.bookingStartDate = "";
      bookingData.value.bookingEndDate = "";
    }
  },
});

const areDateSelected = computed(() => {
  return bookingData.value.bookingStartDate && bookingData.value.bookingEndDate;
});

onMounted(async () => {
  try {
    loadingExtras.value = true;
    extras.value = await extraService.getAll();
  } catch (e) {
    error.value = "Erreur lors du chargement des extras.";
    console.error(e);
  } finally {
    loadingExtras.value = false;
  }
});

const submitBooking = async () => {
  error.value = "";

  // Basic validation
  if (
    !bookingData.value.bookingStartDate ||
    !bookingData.value.bookingEndDate
  ) {
    error.value = "Veuillez sélectionner les dates.";
    return;
  }

  if (bookingData.value.bookingStartDate >= bookingData.value.bookingEndDate) {
    error.value =
      "La date de début doit être strictement antérieure à la date de fin.";
    return;
  }

  if (isNaN(bookingData.value.bookingRoomId)) {
    error.value = "Identifiant de chambre invalide.";
    return;
  }

  const minAllowed = getMinDate();
  if (bookingData.value.bookingStartDate < minAllowed) {
    error.value = "La réservation doit être faite au moins 2 jours à l'avance.";
    return;
  }

  try {
    submitting.value = true;
    const result = await bookingService.createBooking(bookingData.value);
    window.location.href = result.checkoutUrl;
  } catch (e: any) {
    console.error(e);
    if (e.response?.status === 429) {
      error.value =
        "Trop de tentatives. Veuillez patienter quelques instants avant de réessayer.";
    } else if (e.response?.status === 400) {
      error.value =
        e.response?.data?.message ||
        JSON.stringify(e.response?.data) ||
        "Données de réservation invalides.";
    } else {
      error.value =
        e.response?.data?.message ||
        "Une erreur est survenue lors de la réservation.";
    }
    submitting.value = false;
  }
};
</script>

<template>
  <main id="main" class="max-w-7xl mx-auto py-8">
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
          <RouterLink to="/rooms" class="text-gray-600 hover:text-blue-700">
            Les chambres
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
          <RouterLink :to="`/rooms/${room?.roomId}`" class="text-gray-600 hover:text-blue-700">
            Détail de la Chambre {{ room?.roomName ?? "(en chargement)" }}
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
            Formulaire de réservation de la Chambre {{ room?.roomName ?? "(en chargement)" }}
          </span>
        </li>
      </ol>
    </nav>

    <form
      @submit.prevent="submitBooking"
      class="grid grid-cols-1 lg:grid-cols-3 gap-8 items-start"
    >
      <section
        class="lg:col-span-2 bg-white rounded-lg shadow-md overflow-hidden"
      >
        <header>
          <figure class="w-full h-64 relative">
            <img
              v-if="room.roomPicture"
              :src="roomImage"
              :alt="`Chambre ${room.roomName}`"
              class="w-full h-full object-cover"
              loading="lazy"
            />
            <div
              v-else
              class="h-64 bg-linear-to-br from-blue-100 to-purple-100 grid place-items-center"
            >
              <span class="text-7xl">🏨</span>
            </div>
            <figcaption
              class="absolute inset-0 bg-linear-to-b from-transparent to-black p-4 flex flex-col justify-end items-start"
            >
              <h1 class="text-2xl font-bold text-white">
                Réservation pour {{ room.roomName }}
              </h1>
              <p class="text-white font-extralight italic text-sm">
                {{ room.roomDescription }}
              </p>
            </figcaption>
          </figure>
        </header>

        <main class="p-8">
          <!-- Date range picker -->
          <div class="mb-6">
            <label
              for="date-picker"
              class="block mb-2 font-medium text-gray-700"
              >Dates de séjour</label
            >
            <CustomDatePicker v-model="dateRange" :min-date="minDate" />
          </div>

          <fieldset class="mb-6">
            <legend class="block mb-2 font-medium text-gray-700">
              Extras souhaités (Optionnel)
            </legend>

            <div
              v-if="loadingExtras"
              role="status"
              aria-live="polite"
              class="flex justify-center items-center gap-2 text-gray-500 py-4"
            >
              <svg
                aria-hidden="true"
                focusable="false"
                xmlns="http://www.w3.org/2000/svg"
                width="32"
                height="32"
                class="w-5 h-5 animate-spin"
                viewBox="0 0 24 24"
              >
                <path
                  fill="currentColor"
                  d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
                  opacity=".25"
                />
                <path
                  fill="currentColor"
                  d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z"
                />
              </svg>
              <span> Chargement des extras... </span>
            </div>

            <ul v-else class="grid grid-cols-1 md:grid-cols-2 gap-4 mt-2">
              <li
                v-for="extra in extras"
                :key="extra.extraId"
                class="border border-gray-200 rounded-md p-3 hover:bg-gray-50 transition"
              >
                <label
                  :for="'extra-' + extra.extraId"
                  class="flex items-start gap-3 cursor-pointer"
                >
                  <input
                    type="checkbox"
                    :id="'extra-' + extra.extraId"
                    :value="extra.extraId"
                    v-model="bookingData.extrasId"
                    :aria-describedby="'extra-name-' + extra.extraId"
                    class="mt-1 w-4 h-4 text-green-600 rounded border-gray-300"
                  />

                  <div class="flex flex-col w-full">
                    <div class="flex justify-between items-center w-full">
                      <p
                        class="font-medium text-gray-800"
                        :id="'extra-name-' + extra.extraId"
                      >
                        {{ extra.extraName }}
                      </p>
                      <p class="text-sm font-bold text-yellow-500 ml-2">
                        <span class="sr-only">Prix :</span>
                        {{ (extra.extraPrice || 0)?.toFixed(2) }} €
                      </p>
                    </div>
                    <p
                      class="text-sm text-gray-500"
                      v-if="extra.extraDescription"
                    >
                      {{ extra.extraDescription }}
                    </p>
                  </div>
                </label>
              </li>
            </ul>
          </fieldset>
        </main>
      </section>

      <!-- Récapitulatif des prix (Sticky) -->
      <section
        class="lg:col-span-1 bg-white rounded-lg shadow-md p-6 sticky top-24"
      >
        <h2 class="text-xl font-bold text-gray-800 mb-6">Récapitulatif</h2>

        <!-- Affichage des détails des prix -->
        <dl class="mb-6 flex flex-col gap-2">
          <div class="flex justify-between gap-4 pb-1">
            <dt class="block text-sm font-light text-gray-700">
              Prix de base :
            </dt>
            <dd class="text-sm text-gray-700">
              {{ room.roomPrice?.toFixed(2) }} €
            </dd>
          </div>
          <div class="flex justify-between gap-4 pb-1">
            <dt class="block text-sm font-light text-gray-700">
              Nombre de nuits :
            </dt>
            <dd class="text-sm text-gray-700">
              {{ priceOverview.nights }}
              {{ priceOverview.nights > 1 ? "nuit(s)" : "nuit" }}
            </dd>
          </div>
          <div class="flex justify-between gap-4 pb-1">
            <dt class="block text-sm font-light text-gray-700">
              Coût des Extras :
            </dt>
            <dd class="text-sm text-gray-700">
              {{ priceOverview.extraPrice?.toFixed(2) }} €
            </dd>
          </div>

          <hr class="border-gray-200 my-2" />

          <div class="flex justify-between gap-4 pt-2">
            <dt class="block font-bold text-gray-800 text-lg">Total :</dt>
            <dd class="text-2xl font-bold text-blue-600">
              {{
                priceOverview.totalPrice === 0
                  ? room.roomPrice?.toFixed(2)
                  : priceOverview.totalPrice?.toFixed(2)
              }}
              €
            </dd>
          </div>
        </dl>

        <div
          v-if="error"
          role="alert"
          class="bg-red-50 border border-red-200 text-red-700 p-4 rounded-md mb-6 text-sm"
        >
          {{ error }}
        </div>

        <button
          type="submit"
          :aria-busy="submitting"
          :aria-disabled="submitting || !areDateSelected"
          :disabled="submitting || !areDateSelected"
          aria-live="polite"
          class="w-full flex justify-center gap-2 items-center px-6 py-3 bg-green-600 text-white rounded-md hover:bg-green-700 font-medium transition disabled:bg-gray-400 disabled:cursor-not-allowed shadow-sm"
        >
          <svg
            v-if="submitting"
            aria-hidden="true"
            focusable="false"
            xmlns="http://www.w3.org/2000/svg"
            width="20"
            height="20"
            viewBox="0 0 24 24"
            class="animate-spin"
          >
            <path
              fill="currentColor"
              d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
              opacity=".25"
            />
            <path
              fill="currentColor"
              d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z"
            />
          </svg>
          {{ submitting ? "En cours..." : "Réserver" }}
        </button>
      </section>
    </form>
  </main>
</template>

<style>
:root {
  --dp-primary-color: #16a34a; /* green-600 */
}
</style>
