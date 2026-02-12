<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { extraService } from '@/domain/services/extraService';
import { bookingService } from '@/domain/services/bookingService';
import type { Extra } from '@/domain/models/extraModels';
import type { CreateBookingDto } from '@/domain/models/bookingModels';

const route = useRoute();
const router = useRouter();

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
const getMinDate = () => {
    const date = new Date();
    date.setDate(date.getDate() + 2);
    return date.toISOString().split('T')[0];
};

const minDate = ref(getMinDate());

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
        error.value = "Veuillez sélectionner les dates de séjour.";
        return;
    }

    if (bookingData.value.bookingStartDate >= bookingData.value.bookingEndDate) {
        error.value = "La date de début doit être strictement antérieure à la date de fin.";
        return;
    }

    const minAllowed = getMinDate();
    if (bookingData.value.bookingStartDate < minAllowed) {
        error.value = "La réservation doit être faite au moins 2 jours à l'avance.";
        return;
    }

    try {
        submitting.value = true;
        await bookingService.create(bookingData.value);
        successMessage.value = "Réservation effectuée avec succès !";

        // Redirect after short delay
        setTimeout(() => {
            router.push({ name: 'profil' });
        }, 2000);

    } catch (e: any) {
        console.error(e);
        error.value = e.response?.data?.message || "Une erreur est survenue lors de la réservation.";
    } finally {
        submitting.value = false;
    }
};
</script>

<template>
    <main class="max-w-4xl mx-auto p-8">
        <h1 class="text-3xl font-bold mb-8 text-gray-800">Réserver une chambre</h1>

        <div v-if="successMessage" class="bg-green-50 border border-green-200 text-green-700 p-4 rounded-md mb-8">
            {{ successMessage }}
        </div>

        <form v-else @submit.prevent="submitBooking" class="bg-white p-8 rounded-lg shadow-md">

            <!-- Date range picker : I want to implement stylish datepicker on just 2 months using @vuepic/vue-datepicker -->
            <div class="flex flex-col md:flex-row gap-4 mb-6">
                <div class="flex-1">
                    <label for="startDate" class="block mb-2 font-medium text-gray-700">Date de début de la
                        réservation</label>
                    <input type="date" id="startDate" v-model="bookingData.bookingStartDate" required :min="minDate"
                        class="w-full p-3 border border-gray-300 rounded-md focus:ring-2 focus:ring-green-500 focus:border-green-500 outline-none transition" />
                </div>

                <div class="flex-1">
                    <label for="endDate" class="block mb-2 font-medium text-gray-700">Date de fin de la
                        réservation</label>
                    <input type="date" id="endDate" v-model="bookingData.bookingEndDate" required
                        :min="bookingData.bookingStartDate || minDate"
                        class="w-full p-3 border border-gray-300 rounded-md focus:ring-2 focus:ring-green-500 focus:border-green-500 outline-none transition" />
                </div>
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
                                class="mt-1 w-4 h-4 text-green-600 rounded border-gray-300 focus:ring-green-500" />
                            <div class="flex flex-col">
                                <div class="flex items-center gap-2">
                                    <span>{{ emojiExtras[extra.extraId] || '❓' }}</span>
                                    <span class="font-medium text-gray-800">{{ extra.extraName }}</span>
                                </div>
                                <span class="text-sm text-gray-500" v-if="extra.extraDescription">{{
                                    extra.extraDescription }}</span>
                            </div>
                        </label>
                    </div>
                </div>
            </div>

            <div v-if="error" class="bg-red-50 border border-red-200 text-red-700 p-4 rounded-md mb-6">
                {{ error }}
            </div>

            <div class="flex justify-end gap-4 mt-8">
                <button type="submit" :disabled="submitting"
                    class="px-6 py-3 bg-green-600 text-white rounded-md hover:bg-green-700 font-medium transition disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2">
                    <svg v-if="submitting" xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24"
                        class="animate-spin">
                        <path fill="currentColor"
                            d="M12,1A11,11,0,1,0,23,12,11,11,0,0,0,12,1Zm0,19a8,8,0,1,1,8-8A8,8,0,0,1,12,20Z"
                            opacity=".25" />
                        <path fill="currentColor"
                            d="M12,4a8,8,0,0,1,7.89,6.7A1.5,1.5,0,0,0,21.38,12h0a1.5,1.5,0,0,0,1.48-1.75,11,11,0,0,0-21.72,0A1.5,1.5,0,0,0,2.62,12h0a1.5,1.5,0,0,0,1.48-1.75A8,8,0,0,1,12,4Z" />
                    </svg>
                    {{ submitting ? 'Réservation en cours...' : 'Confirmer la réservation' }}
                </button>
            </div>
        </form>
    </main>
</template>

<style scoped>
/* No custom CSS needed anymore, using Tailwind classes */
</style>
