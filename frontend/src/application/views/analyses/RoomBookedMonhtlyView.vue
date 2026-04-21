<script setup lang="ts">
import { ref, onMounted, watch } from "vue"
import type { RoomsBookedMonthly, RoomMonthlyDto } from '@/domain/models/Analyses/RoomsBookedMonthlyModels'
import { GetRoomsBookedMonthly } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Bar } from 'vue-chartjs'
import { Chart as ChartJS, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from 'chart.js'
import type { ChartOptions, ChartData as ChartJSData } from 'chart.js'

import { YEARS, MONTHS } from "@/application/composables/elementsChart"

const loading = ref<boolean>(false)
const dataAlreadyLoaded = ref<RoomsBookedMonthly[]>([])
const year = ref<number | null>(new Date().getFullYear())
const roomsMonthly = ref<RoomMonthlyDto[] | null>(null)

// ------- GESTION DU GRAPHIQUE
ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend)

// Données initiales
const chartData = ref<ChartJSData<'bar', number[], string>>({
  labels: MONTHS,
  datasets: []
})

// Options du graphique empilé
const chartOptions = ref<ChartOptions<'bar'>>({
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { display: true, position: 'bottom' },
    title: { display: true, text: `Nombre de Jours Réservés par Chambre par Mois pour l'Année selectionnée` }
  },
  scales: {
    x: { stacked: true },
    y: { 
      stacked: true,
      beginAtZero: true,
      title: { display: true, text: 'Nombre de jours réservés' }
    }
  }
})

// ------- RECUPERATION DES DONNEES
const alreadyData = () => dataAlreadyLoaded.value.find(d => d.year === year.value)

const fetchRoomsBookedMonthly = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    roomsMonthly.value = cached.roomsMonthly
  } else {
    try {
      const response = await GetRoomsBookedMonthly(year.value)
      dataAlreadyLoaded.value.push(response)
      year.value = response.year
      roomsMonthly.value = response.roomsMonthly
    } catch (error) {
      showToastMessage("Échec de la récupération des données.", "error")
    }
  }

  // Préparer le dataset pour ChartJS
  if (roomsMonthly.value && roomsMonthly.value.length) {
    chartData.value.datasets = roomsMonthly.value.map((room, index) => ({
      label: room.roomName,
      data: MONTHS.map((_, monthIndex) => {
        const monthData = room.months.find(m => m.month === monthIndex + 1)
        return monthData?.bookedDays ?? 0
      }),
      backgroundColor: `hsl(${(index * 50) % 360}, 70%, 50%)`
    }))
  }

  loading.value = false
}

watch(year, () =>
  fetchRoomsBookedMonthly()
)

onMounted(fetchRoomsBookedMonthly)

// ------- GESTION NOTIFICATION
const showToast = ref(false)
const toastMessage = ref("")
const toastType = ref<"success" | "error">("success")

const showToastMessage = (message: string, type: "success" | "error") => {
  toastMessage.value = message
  toastType.value = type
  showToast.value = true
  setTimeout(() => { showToast.value = false }, 3000)
}
</script>

<template>
    <section class="w-full">
        <h1 class="title">Nombre de Jour Réservés par Chambre par Mois pour l'Année sélectionnée</h1>

        <form class="flex gap-2 mb-4">
          <label for="year-select" class="sr-only">Année sélectionné :</label>
          <select name="year" id="year-select" v-model="year">
            <option v-for="y in YEARS" :key="y" :value="y">{{ y }}</option>
          </select>
        </form>

        <LoadIcon v-if="loading"/>

        <div class="chart-container" v-else-if="roomsMonthly && chartData.datasets.length">
          <Bar
            :key="`chart-${year}`"
            :options="chartOptions"
            :data="chartData"
            :aria-label="`Graphique montrant le Nombre de Jour Réservés par Chambre par Mois pour l'Année ${year}`"
          />
        </div>

        <p v-else class="no-chart">Il n'y a aucune donnée pour cette année.</p>

        <ToastComp
            :show="showToast"
            :message="toastMessage"
            :type="toastType"
            @close="showToast = false"
        />
    </section>
</template>