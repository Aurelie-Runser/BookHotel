<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { bookingService } from '@/domain/services/bookingService'
import type { BookingConfirmation } from '@/domain/models/bookingModels'

const route = useRoute()
const router = useRouter()

const booking = ref<BookingConfirmation | null>(null)
const loading = ref(true)
const error = ref('')

const confirmBooking = async () => {
  const sessionId = route.query.session_id as string
  if (!sessionId) {
    error.value = 'Session invalide. Aucun identifiant de session fourni.'
    loading.value = false
    return
  }

  loading.value = true
  error.value = ''

  try {
    booking.value = await bookingService.confirmBooking(sessionId)
  } catch (err: any) {
    error.value = err.response?.data?.message || 'Une erreur est survenue lors de la confirmation de votre reservation.'
  } finally {
    loading.value = false
  }
}

const formatDate = (dateStr: string) => {
  return new Date(dateStr).toLocaleDateString('fr-FR', {
    weekday: 'long',
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

onMounted(() => {
  confirmBooking()
})
</script>

<template>
  <main id="main" class="min-h-screen bg-gray-50 flex items-center justify-center px-4 py-12">
    <h1 class="sr-only">Confirmation de réservation</h1>

    <!-- Loading -->
    <div v-if="loading" role="status" aria-live="polite" class="text-center">
      <div aria-hidden="true" class="inline-block w-12 h-12 border-4 border-blue-200 border-t-blue-600 rounded-full animate-spin mb-6"></div>
      <h2 class="text-lg text-gray-600">Confirmation de votre reservation en cours...</h2>
    </div>

    <!-- Success -->
    <section v-else-if="booking" class="max-w-lg w-full bg-white rounded-2xl shadow-lg p-8 text-center">
      <div aria-hidden="true" class="w-20 h-20 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-6">
        <svg class="w-10 h-10 text-green-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7" />
        </svg>
      </div>

      <h2 class="text-3xl font-bold text-gray-900 mb-2">Réservation confirmée !</h2>
      <p class="text-gray-500 mb-8">Votre paiement a été traité avec succes.</p>

      <dl class="bg-gray-50 rounded-xl p-6 text-left space-y-4 mb-8">
        <div class="flex justify-between items-center">
          <dt class="text-gray-500">Chambre</dt>
          <dd class="font-semibold text-gray-900">{{ booking.bookingRoomName }}</dd>
        </div>
        <div class="border-t border-gray-200"></div>
        <div class="flex justify-between items-center">
          <dt class="text-gray-500">Arrivée</dt>
          <dd class="font-semibold text-gray-900">{{ formatDate(booking.bookingStartDate) }}</dd>
        </div>
        <div class="flex justify-between items-center">
          <dt class="text-gray-500">Départ</dt>
          <dd class="font-semibold text-gray-900">{{ formatDate(booking.bookingEndDate) }}</dd>
        </div>
        <div class="border-t border-gray-200"></div>
        <div class="flex justify-between items-center">
          <dt class="text-gray-500">Total</dt>
          <dd class="text-2xl font-bold text-blue-600">{{ booking.bookingTotalPrice.toFixed(2) }} &euro;</dd>
        </div>
        <div class="flex justify-between items-center">
          <dt class="text-gray-500">Statut</dt>
          <dd class="inline-block px-3 py-1 text-sm font-medium rounded-full bg-green-100 text-green-800">
            {{ booking.bookingPaymentStatus }}
          </dd>
        </div>
      </dl>

      <RouterLink to="/profil"
        class="w-full px-6 py-3 bg-blue-600 text-white rounded-lg font-semibold hover:bg-blue-700 transition"
      >
        Voir mes reservations
      </RouterLink>
    </section>

    <!-- Error -->
    <section v-else role="alert" class="max-w-lg w-full bg-white rounded-2xl shadow-lg p-8 text-center">
      <div aria-hidden="true" class="w-20 h-20 bg-red-100 rounded-full flex items-center justify-center mx-auto mb-6">
        <svg class="w-10 h-10 text-red-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M6 18L18 6M6 6l12 12" />
        </svg>
      </div>

      <h2 class="text-3xl font-bold text-gray-900 mb-2">Erreur de confirmation</h2>
      <p class="text-gray-500 mb-8">{{ error }}</p>

      <div class="flex gap-4">
        <button type="button"
          @click="confirmBooking"
          class="flex-1 px-6 py-3 bg-blue-600 text-white rounded-lg font-semibold hover:bg-blue-700 transition"
        >
          Réessayer
        </button>
        <RouterLink to="/"
          class="flex-1 px-6 py-3 border border-gray-300 text-gray-700 rounded-lg font-semibold hover:bg-gray-50 transition"
        >
          Retour a l'accueil
        </RouterLink>
      </div>
    </section>
  </main>
</template>
