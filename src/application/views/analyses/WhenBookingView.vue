<script setup lang="ts">
import { ref, onMounted } from "vue"
import type { WhenBooking, RoomsWeeks } from '@/domain/models/Analyses/WhenBookingModels'
import { GetWhenBooking } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Line } from 'vue-chartjs'
import { Chart as ChartJS,  CategoryScale,  LinearScale,  PointElement,  LineElement,  Title,  Tooltip,  Legend } from 'chart.js'
import type {ChartOptions, ChartData as ChartJSData } from 'chart.js'
import { TAILWIND_COLORS, YEARS } from "@/application/composables/elementsChart"

const loading = ref<boolean>(false)

const dataAlreadyLoaded = ref<WhenBooking[]>([])

const year = ref<number | null>(null)
const roomsWeeks = ref<RoomsWeeks[] | null>([])

// ------- GESTION DU GRAPHIQUE
const weeksLabels = Array.from({ length: 52 }, (_, i) => `S${i + 1}`)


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
                <option v-for="y in YEARS" :key="y" :value="y">{{ y }}</option>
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