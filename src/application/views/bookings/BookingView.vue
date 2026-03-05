<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import CustomDatePicker from '@/application/components/CustomDatePicker.vue';
import { extraService } from '@/domain/services/extraService';
import { bookingService } from '@/domain/services/bookingService';
import { roomService } from '@/domain/services/roomService';
import type { Room } from '@/domain/models/roomModels';
import type { Extra } from '@/domain/models/extraModels';
import type { CreateBookingDto } from '@/domain/models/bookingModels';
import { extractErrorMessage } from '@/infrastructure/utils/errorHandler';

const route = useRoute();
const router = useRouter();

interface PriceOverview {
    basePrice: number;
    nights: number;
    extraPrice: number;
    totalPrice: number;
}

const emojiExtras: Record<number, string> = {
    1: '🥐',
    2: '🧖‍♀️',
    3: '🅿️',
    4: '🍾',
    5: '🌹',
    6: '👶',
    7: '⏰',
    8: '🕓',
    9: '🧺',
    10: '🛎️'
};

const room = ref<Room>({} as Room);
const errorMessage = ref('');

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
  if (!room.value?.roomPictureUrl) return '/room.jpg'
  return `data:image/jpeg;base64,${room.value.roomPictureUrl}`
})

const bookingData = ref<CreateBookingDto>({
    bookingStartDate: '',
    bookingEndDate: '',
    bookingRoomId: Number(route.params.id),
    extrasId: []
});

const extras = ref<Extra[]>([]);
const loadingExtras = ref(false);
const submitting = ref(false);
const error = ref('');
const successMessage = ref('');

// Calculate min date (Today + 2 days)
const getMinDate = (): string => {
    const date = new Date();
    date.setDate(date.getDate() + 2);
    return date.toISOString().slice(0, 10);
};

const priceOverview = computed<PriceOverview>(() => {
    if (!areDateSelected.value) return {
        basePrice: 0,
        nights: 0,
        extraPrice: 0,
        totalPrice: 0
    };

    const startDate = new Date(bookingData.value.bookingStartDate);
    const endDate = new Date(bookingData.value.bookingEndDate);
    const nights = (endDate.getTime() - startDate.getTime()) / (1000 * 60 * 60 * 24);

    const basePrice = room.value.roomPrice || 0;

    const extraPrice = extras.value.reduce((acc, extra) => {
        if (bookingData.value.extrasId.includes(extra.extraId)) {
            return acc + (extra.extraPrice || 0);
        }
        return acc;
    }, 0);

    return {
        basePrice,
        nights,
        extraPrice,
        totalPrice: basePrice * nights + extraPrice || 0
    }
});

const minDate = ref(new Date(getMinDate()));

const dateRange = computed({
    get: () => {
        if (bookingData.value.bookingStartDate && bookingData.value.bookingEndDate) {
            return [new Date(bookingData.value.bookingStartDate), new Date(bookingData.value.bookingEndDate)];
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
                const month = String(date.getMonth() + 1).padStart(2, '0');
                const day = String(date.getDate()).padStart(2, '0');
                return `${year}-${month}-${day}`;
            };

            bookingData.value.bookingStartDate = formatDate(dates[0]);
            bookingData.value.bookingEndDate = formatDate(dates[1]);
        } else if (dates && dates[0] && !dates[1]) {
             // Only start date selected
            //  On affiche la date de début
             const formatDate = (date: Date) => {
                const year = date.getFullYear();
                const month = String(date.getMonth() + 1).padStart(2, '0');
                const day = String(date.getDate()).padStart(2, '0');
                return `${year}-${month}-${day}`;
            };
            bookingData.value.bookingStartDate = formatDate(dates[0]);
            bookingData.value.bookingEndDate = '';
        } else {
            bookingData.value.bookingStartDate = '';
            bookingData.value.bookingEndDate = '';
        }
    }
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
    error.value = '';
    successMessage.value = '';

    // Basic validation
    if (!bookingData.value.bookingStartDate || !bookingData.value.bookingEndDate) {
        error.value = "Veuillez sélectionner les dates.";
        return;
    }

    if (bookingData.value.bookingStartDate >= bookingData.value.bookingEndDate) {
        error.value = "La date de début doit être strictement antérieure à la date de fin.";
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
            error.value = "Trop de tentatives. Veuillez patienter quelques instants avant de réessayer.";
        } else if (e.response?.status === 400) {
             error.value = e.response?.data?.message || JSON.stringify(e.response?.data) || "Données de réservation invalides.";
        } else {
            error.value = e.response?.data?.message || "Une erreur est survenue lors de la réservation.";
        }
        submitting.value = false;
    }
};
</script>

<template>
    <main class="max-w-7xl mx-auto p-8">

        <button class="flex items-center justify-center gap-2 text-blue-600 px-4 py-2 mb-4 rounded-md hover:bg-blue-100 transition" @click="router.push({ name: 'rooms' })">
            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="lucide lucide-arrow-left-icon lucide-arrow-left w-4 h-4"><path d="m12 19-7-7 7-7"/><path d="M19 12H5"/></svg>
            Retour à la liste des chambres
        </button>

        <div v-if="successMessage" class="bg-green-50 border border-green-200 text-green-700 p-4 rounded-md mb-8">
            {{ successMessage }}
        </div>

        <form v-else @submit.prevent="submitBooking" class="grid grid-cols-1 lg:grid-cols-3 gap-8 items-start">
            <div class="lg:col-span-2 bg-white rounded-lg shadow-md overflow-hidden">
                <div class="w-full h-64 relative">
                    <img :src="roomImage" alt="Image de la chambre" class="w-full h-full object-cover">
                    <div class="absolute inset-0 bg-linear-to-b from-transparent to-black p-4 flex flex-col justify-end items-start">
                        <h2 class="text-2xl font-bold text-white">Réservation pour {{ room.roomName }}</h2>
                        <p class="text-white font-extralight italic text-sm">{{ room.roomDescription }}</p>
                    </div>
                </div>

                <div class="p-8">
                    <!-- Date range picker -->
                    <div class="mb-6">
                        <label class="block mb-2 font-medium text-gray-700">Dates de séjour</label>
                        <CustomDatePicker
                            v-model="dateRange"
                            :min-date="minDate"
                        />
                    </div>

                    <div class="mb-6">
                        <label class="block mb-2 font-medium text-gray-700">Extras souhaités (Optionnel)</label>
                        <div v-if="loadingExtras" class="flex justify-center items-center gap-2 text-gray-500 py-4">
                            <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" class="w-5 h-5 animate-spin"
                                viewBox="0 0 24 24">
                                <path fill="currentColor"
                                    d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
                                    opacity=".25" />
                                <path fill="currentColor"
                                    d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z" />
                            </svg>
                            Chargement des extras...
                        </div>
                        <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-4 mt-2">
                            <div v-for="extra in extras" :key="extra.extraId"
                                class="border border-gray-200 rounded-md p-3 hover:bg-gray-50 transition">
                                <label :for="'extra-' + extra.extraId" class="flex items-start gap-3 cursor-pointer">
                                    <input type="checkbox" :id="'extra-' + extra.extraId" :value="extra.extraId"
                                        v-model="bookingData.extrasId"
                                        class="mt-1 w-4 h-4 text-green-600 rounded border-gray-300" />
                                    <div class="flex flex-col w-full">
                                        <div class="flex justify-between items-center w-full">
                                            <div class="flex items-center gap-2">
                                                <span>{{ emojiExtras[extra.extraId] || '❓' }}</span>
                                                <span class="font-medium text-gray-800">{{ extra.extraName }}</span>
                                            </div>
                                            <span class="text-sm font-bold text-yellow-500 ml-2">{{ (extra.extraPrice || 0)?.toFixed(2) }} €</span>
                                        </div>
                                        <span class="text-sm text-gray-500" v-if="extra.extraDescription">{{
                                            extra.extraDescription }}</span>
                                    </div>
                                </label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Récapitulatif des prix (Sticky) -->
            <div class="lg:col-span-1 bg-white rounded-lg shadow-md p-6 sticky top-24">
                <h3 class="text-xl font-bold text-gray-800 mb-6">Récapitulatif</h3>

                <!-- Affichage des détails des prix -->
                <div class="mb-6 flex flex-col gap-2">
                    <div class="flex justify-between gap-4 pb-1">
                        <label class="block text-sm font-light text-gray-700">Prix de base :</label>
                        <p class="text-sm text-gray-700">{{ room.roomPrice?.toFixed(2) }} €</p>
                    </div>
                    <div class="flex justify-between gap-4 pb-1">
                        <label class="block text-sm font-light text-gray-700">Nombre de nuits :</label>
                        <p class="text-sm text-gray-700">{{ priceOverview.nights }} {{ priceOverview.nights > 1 ? 'nuit(s)' : 'nuit' }}</p>
                    </div>
                    <div class="flex justify-between gap-4 pb-1">
                        <label class="block text-sm font-light text-gray-700">Coût des Extras :</label>
                        <p class="text-sm text-gray-700">{{ priceOverview.extraPrice?.toFixed(2) }} €</p>
                    </div>

                    <hr class="border-gray-200 my-2">

                    <div class="flex justify-between gap-4 pt-2">
                        <label class="block font-bold text-gray-800 text-lg">Total :</label>
                        <p class="text-2xl font-bold text-blue-600">{{ priceOverview.totalPrice === 0 ? room.roomPrice?.toFixed(2) : priceOverview.totalPrice?.toFixed(2) }}  €</p>
                    </div>
                </div>

                <div v-if="error" class="bg-red-50 border border-red-200 text-red-700 p-4 rounded-md mb-6 text-sm">
                    {{ error }}
                </div>

                <button type="submit" :disabled="submitting || !areDateSelected"
                    class="w-full flex justify-center gap-2 items-center px-6 py-3 bg-green-600 text-white rounded-md hover:bg-green-700 font-medium transition disabled:bg-gray-400 disabled:cursor-not-allowed shadow-sm">
                    <svg v-if="submitting" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24"
                        class="animate-spin">
                        <path fill="currentColor"
                            d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
                            opacity=".25" />
                        <path fill="currentColor"
                            d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z" />
                    </svg>
                    {{ submitting ? 'En cours...' : 'Réserver' }}
                </button>

                <p class="text-xs text-gray-400 mt-4 text-center">
                    Psssssssst!!! Votre banquier vous remercie d'avance... mais pas tout de suite ! 😄
                </p>
            </div>
        </form>
    </main>
</template>

<style>
:root {
    --dp-primary-color: #16a34a; /* green-600 */
}
</style>
