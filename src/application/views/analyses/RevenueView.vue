<script setup lang="ts">
import { ref, onMounted, watch } from "vue"
import type { RevenueMonthly, RoomRevenueMonthly } from '@/domain/models/Analyses/RevenueMonthlyModels'
import { GetRevenueMonthly } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Bar } from 'vue-chartjs'
import { Chart as ChartJS, Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale } from 'chart.js'
import type {ChartOptions, ChartData as ChartJSData } from 'chart.js'

import { YEARS } from "@/application/composables/elementsChart"

const loading = ref<boolean>(false)

const dataAlreadyLoaded = ref<RevenueMonthly[]>([])

const year = ref<number | null>(new Date().getFullYear())
const month = ref<number | null>(new Date().getMonth())
const rooms = ref<RoomRevenueMonthly[] | null>([])

// ------- GESTION DU GRAPHIQUE
ChartJS.register(Title, Tooltip, Legend, BarElement, CategoryScale, LinearScale)

// Données initiales
const chartData = ref<ChartJSData<'bar', number[], string>>({
  labels: [],
  datasets: [
    {
      label: 'Revenue (€)',
      data: [],
      backgroundColor: 'oklch(71.5% 0.143 215.221)',
      yAxisID: 'y'
    },
    {
      label: 'Jours Réservés',
      data: [],
      backgroundColor: 'oklch(48.8% 0.243 264.376)',
      yAxisID: 'y1'
    }
  ]
})

// Options du graphique
const chartOptions = ref<ChartOptions<'bar'>>({
  responsive: true,
  plugins: {
    legend: { display: true },
    title: { display: true, text: `C.A & Jours Réservés par Chambre pour le mois sélectionné` }
  },
  scales: {
    y: {
      type: 'linear',
      display: true,
      position: 'left',
      beginAtZero: true,
      title: { display: true, text: 'Revenue (€)' }
    },
    y1: {
      type: 'linear',
      display: true,
      position: 'right',
      beginAtZero: true,
      grid: { drawOnChartArea: false },
      title: { display: true, text: 'Jours Réservés' }
    }
  }
})


// ------- RECUPERATION DES DONNEES
const alreadyData = () => {
  return dataAlreadyLoaded.value.find(d => d.year == year.value && d.month == month.value)
}

const fetchRevenueMonthly = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    rooms.value = cached.rooms
  } else {

    try {
      const response = await GetRevenueMonthly(year.value, month.value)
      dataAlreadyLoaded.value.push(response)
      year.value = response.year
      month.value = response.month
      rooms.value = response.rooms
    } catch (error) {
      showToastMessage("Échec de la récupération des données.", "error")
    }
  }

  if (rooms.value) {
    chartData.value.labels = rooms.value.map(r => r.roomName)
    chartData.value.datasets[0]!.data = rooms.value.map(r => r.revenue)
    chartData.value.datasets[1]!.data = rooms.value.map(r => r.days)
  }

  loading.value = false
}

watch([year, month], () => {
  fetchRevenueMonthly()
})

onMounted(fetchRevenueMonthly)



// ------- GESTION NOTIFICATION
const showToast = ref(false)
const toastMessage = ref("")
const toastType = ref<"success" | "error">("success")

const showToastMessage = (message: string, type: "success" | "error") => {
  toastMessage.value = message
  toastType.value = type
  showToast.value = true
  setTimeout(() => {
    showToast.value = false
  }, 3000)
}
</script>

<template>
    <section class="w-full">
        <h1 class="title">C.A & Jours Réservés par Chambre pour le Mois sélectionné</h1>

        <form class="flex gap-2 mb-4">
          <label for="year-select" class="sr-only">Année sélectionné :</label>
          <select name="year" id="year-select" v-model="year">
            <option v-for="y in YEARS" :key="y" :value="y">{{ y }}</option>
          </select>
          
          <label for="month-select" class="sr-only">Mois sélectionné :</label>
          <select name="month" id="month-select" v-model="month" class="capitalize">
            <option v-for="m in 12" :key="m" :value="m">
              {{ new Intl.DateTimeFormat('fr-FR', { month: 'long' }).format(new Date(2024, m - 1)) }}
            </option>
          </select>
        </form>

        <LoadIcon v-if="loading"/>

        <Bar v-else-if="rooms && chartData.datasets.length"
          :key="`chart-${year}-${month}`"
          :options="chartOptions"
          :data="chartData"
          :aria-label="`Graphique comparant les chiffres d'affaires et les jours réservés par chambre pour le mois de ${month}/${year}`"
        />

        <p v-else class="no-chart">Il n'y a aucune donnée pour ce mois.</p>

        <ToastComp
            :show="showToast"
            :message="toastMessage"
            :type="toastType"
            @close="showToast = false"
        />
    </section>
</template>