<script setup lang="ts">
import { ref, onMounted } from "vue"
import type { WhenBooking, RoomsWeeks } from '@/domain/models/Analyses/WhenBookingModels'
import { GetWhenBooking } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Line } from 'vue-chartjs'
import { Chart as ChartJS,  CategoryScale,  LinearScale,  PointElement,  LineElement,  Title,  Tooltip,  Legend } from 'chart.js'
import type {ChartOptions, ChartData as ChartJSData } from 'chart.js'

const loading = ref<boolean>(false)

const dataAlreadyLoaded = ref<WhenBooking[]>([])

const year = ref<number | null>(null)
const roomsWeeks = ref<RoomsWeeks[] | null>([])

// ------- GESTION DU GRAPHIQUE
const weeksLabels = Array.from({ length: 52 }, (_, i) => `S${i + 1}`)

const TAILWIND_COLORS = [
  { border: '#14b8a6', background: 'rgba(20, 184, 166, 0.2)' }, // teal-500
  { border: '#06b6d4', background: 'rgba(6, 182, 212, 0.2)' },  // cyan-500
  { border: '#0ea5e9', background: 'rgba(14, 165, 233, 0.2)' }, // sky-500
  { border: '#3b82f6', background: 'rgba(59, 130, 246, 0.2)' }, // blue-500
  { border: '#2dd4bf', background: 'rgba(45, 212, 191, 0.2)' }, // teal-400
  { border: '#6366f1', background: 'rgba(99, 102, 241, 0.2)' }, // indigo-500
  { border: '#22d3ee', background: 'rgba(34, 211, 238, 0.2)' }, // cyan-400
  { border: '#38bdf8', background: 'rgba(56, 189, 248, 0.2)' }, // sky-400
  { border: '#60a5fa', background: 'rgba(96, 165, 250, 0.2)' }, // blue-400
  { border: '#818cf8', background: 'rgba(129, 140, 248, 0.2)' } // indigo-400
]


ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend
)

// Données initiales
const chartData = ref<ChartJSData<'line', number[], string>>({
  labels: [],
  datasets: []
})

// Options du graphique
const chartOptions = ref<ChartOptions<'line'>>({
  responsive: true,
  interaction: {
    mode: 'nearest',
    intersect: false
  },
  plugins: {
    title: {
      display: true,
      text: 'Occupation hebdomadaire des chambres'
    }
  },
  scales: {
    y: {
      beginAtZero: true,
      ticks: {
        precision: 0   // toujours entier (jours)
      },
      title: {
        display: true,
        text: 'Jours réservés'
      }
    },
    x: {
      title: {
        display: true,
        text: 'Semaines'
      }
    }
  }
})


const buildChartData = () => {
  if (!roomsWeeks.value) return

  chartData.value.labels = weeksLabels

  chartData.value.datasets = roomsWeeks.value.map((room, index) => {
    // tableau de 52 semaines initialisé à 0
    const data = Array(52).fill(0)

    room.weeks.forEach(w => {
      if (w.weekNumber >= 1 && w.weekNumber <= 52) {
        data[w.weekNumber - 1] = w.bookedDays
      }
    })

    const color = TAILWIND_COLORS[index % TAILWIND_COLORS.length]

    return {
      label: room.roomName,
      data,
      borderColor: color!.border,
      backgroundColor: color!.background,
      tension: 0.3,
      fill: false,
      borderWidth: 2,
      pointBackgroundColor: color!.border,
      pointRadius: 3
    }
  })
}

// ------- RECUPERATION DES DONNEES
const alreadyData = () => {
  return dataAlreadyLoaded.value.find(d => d.year == year.value)
}

const fetchWhenBooking = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    roomsWeeks.value = cached.roomsWeeks
  } else {

    try {
      const response = await GetWhenBooking(year.value)
      dataAlreadyLoaded.value.push(response)
      year.value = response.year
      roomsWeeks.value = response.roomsWeeks
    } catch (error) {
      showToastMessage("Échec de la récupération des données.", "error")
    }
  }

  buildChartData()
  loading.value = false
}


onMounted(fetchWhenBooking)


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
        <h1 class="title">Occupation hebdomadaire des Chambres pour l'Année sélectionnée</h1>

        <form>
            <label for="year-select" class="sr-only">Année sélectionné :</label>
            <select name="year" id="year-select" v-model="year" @change="fetchWhenBooking">
                <option value="2024">2024</option>
                <option value="2025">2025</option>
                <option value="2026">2026</option>
            </select>
        </form>

        <LoadIcon v-if="loading"/>
    
        <Line v-else-if="roomsWeeks && chartData.datasets.length"
          :key="`chart-${year}`"
          :data="chartData"
          :options="chartOptions"
          :aria-label="`Occupation hebdomadaire des chambres pour l'année ${year}`"
        />

        <p v-else class="no-chart">Il n'y a aucune donnée pour cette année.</p>

        <ToastComp
            :show="showToast"
            :message="toastMessage"
            :type="toastType"
            @close="showToast = false"
        />
    </section>
</template>