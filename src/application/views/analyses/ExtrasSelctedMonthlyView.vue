<script setup lang="ts">
import { ref, onMounted, watch } from "vue"
import type { ExtrasSelectedMonthly, ExtrasSelected } from '@/domain/models/Analyses/ExtrasSelectedMonthlyModels'
import { GetExtrasAveragedMonthly } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Line } from 'vue-chartjs'
import { Chart as ChartJS,  CategoryScale,  LinearScale,  PointElement,  LineElement,  Title,  Tooltip,  Legend } from 'chart.js'
import type {ChartOptions, ChartData as ChartJSData } from 'chart.js'

import { YEARS, MONTHS } from "@/application/composables/elementsChart"

const loading = ref<boolean>(false)

const dataAlreadyLoaded = ref<ExtrasSelectedMonthly[]>([])

const year = ref<number | null>(new Date().getFullYear())
const month = ref<number | null>(new Date().getMonth())
const extras = ref<ExtrasSelected[] | null>(null)

// ------- GESTION DU GRAPHIQUE
ChartJS.register( CategoryScale, LinearScale, PointElement, LineElement, Title, Tooltip, Legend )

// Données initiales
const chartData = ref<ChartJSData<'line', number[], string>>({
  labels: MONTHS,
  datasets: [
    {
      label: 'Nombre d\'extras sélectionnés',
      data: [],
      backgroundColor: 'oklch(54.6% 0.245 262.881)',
      borderWidth: 2,
      pointBorderWidth: 7,
      borderColor: 'oklch(48.8% 0.243 264.376)',
      yAxisID: 'y',
      pointHoverBorderWidth: 10,
      hoverBackgroundColor: 'oklch(62.3% 0.214 259.815)',
    },
  ]
})

// Options du graphique
const chartOptions = ref<ChartOptions<'line'>>({
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: { display: true, position: 'bottom' },
    title: { display: true, text: `Évolution du Nombre d'Extras sélectionné par Mois pour l'Année sélectionnée` }
  },
  scales: {
    y: {
      type: 'linear',
      display: true,
      position: 'left',
      beginAtZero: true,
      title: { display: true, text: 'Nbr d\'extras réservé' }
    }
  }
})


// ------- RECUPERATION DES DONNEES
const alreadyData = () => {
  return dataAlreadyLoaded.value.find(d => d.year == year.value)
}

const fetchExtrasSelectedMonthly = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    extras.value = cached.extras
  } else {

    try {
      const response = await GetExtrasAveragedMonthly(year.value)
      dataAlreadyLoaded.value.push(response)
      year.value = response.year
      extras.value = response.extras
    } catch (error) {
      showToastMessage("Échec de la récupération des données.", "error")
    }
  }

  if (extras.value) {
    chartData.value.datasets[0]!.data = extras.value.map(r => r.nbrSelected)
  }

  loading.value = false
}

watch(year, () => {
  fetchExtrasSelectedMonthly()
})

onMounted(fetchExtrasSelectedMonthly)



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
        <h1 class="title">Évolution du Nombre d'Extras sélectionné par Mois pour l'Année sélectionnée</h1>

        <form class="flex gap-2 mb-4">
          <label for="year-select" class="sr-only">Année sélectionné :</label>
          <select name="year" id="year-select" v-model="year">
            <option v-for="y in YEARS" :key="y" :value="y">{{ y }}</option>
          </select>
        </form>

        <LoadIcon v-if="loading"/>

        <div class="chart-container" v-else-if="extras && chartData.datasets.length">
          <Line
            :key="`chart-${year}`"
            :options="chartOptions"
            :data="chartData"
            :aria-label="`Graphique montrant l'évolution du Chiffre d'Affaire total de chaque Mois pour l'Année ${year}`"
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