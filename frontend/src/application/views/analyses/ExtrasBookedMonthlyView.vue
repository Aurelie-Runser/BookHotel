<script setup lang="ts">
import { ref, onMounted, watch } from "vue"
import type { ExtrasBookedMonthlyResponse, ExtraBookedMonthly } from "@/domain/models/Analyses/ExtrasBookedMonthlyModels"
import { GetExtrasBookedMonthly } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

import { Bar } from "vue-chartjs"
import { Chart as ChartJS, CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend } from "chart.js"
import type { ChartOptions, ChartData as ChartJSData } from "chart.js"

import { YEARS, MONTHS } from "@/application/composables/elementsChart"

const loading = ref<boolean>(false)
const dataAlreadyLoaded = ref<ExtrasBookedMonthlyResponse[]>([])
const year = ref<number | null>(new Date().getFullYear())
const extrasMonthly = ref<ExtraBookedMonthly[] | null>(null)

ChartJS.register(CategoryScale, LinearScale, BarElement, Title, Tooltip, Legend)

const chartData = ref<ChartJSData<"bar", number[], string>>({
  labels: MONTHS,
  datasets: [],
})

const chartOptions = ref<ChartOptions<"bar">>({
  responsive: true,
  plugins: {
    legend: { display: true },
    title: { display: true, text: "Détail des extras sélectionnés par mois" },
  },
  scales: {
    x: { stacked: true },
    y: {
      stacked: true,
      beginAtZero: true,
      title: { display: true, text: "Nombre de sélections" },
    },
  },
})

const alreadyData = () => dataAlreadyLoaded.value.find((d) => d.year === year.value)

const buildChart = () => {
  if (!extrasMonthly.value || extrasMonthly.value.length === 0) {
    chartData.value.datasets = []
    return
  }

  chartData.value.datasets = extrasMonthly.value.map((extra, index) => ({
    label: extra.extraName,
    data: MONTHS.map((_, monthIndex) => {
      const monthData = extra.months.find((m) => m.month === monthIndex + 1)
      return monthData?.selectedCount ?? 0
    }),
    backgroundColor: `hsl(${(index * 45) % 360}, 70%, 50%)`,
  }))
}

const fetchExtrasBookedMonthly = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    extrasMonthly.value = cached.extrasMonthly
    buildChart()
    loading.value = false
    return
  }

  try {
    const response = await GetExtrasBookedMonthly(year.value)
    dataAlreadyLoaded.value.push(response)
    year.value = response.year
    extrasMonthly.value = response.extrasMonthly
    buildChart()
  } catch (error) {
    showToastMessage("Échec de la récupération des données.", "error")
  } finally {
    loading.value = false
  }
}

watch(year, () => fetchExtrasBookedMonthly())
onMounted(fetchExtrasBookedMonthly)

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
    <h1 class="title">Détail des Extras sélectionnés par mois</h1>

    <form class="flex gap-2 mb-4">
      <label for="year-select-extras-booked" class="sr-only">Année sélectionnée :</label>
      <select name="year" id="year-select-extras-booked" v-model="year">
        <option v-for="y in YEARS" :key="y" :value="y">{{ y }}</option>
      </select>
    </form>

    <LoadIcon v-if="loading"/>

    <Bar
      v-else-if="extrasMonthly && chartData.datasets.length"
      :key="`chart-${year}`"
      :options="chartOptions"
      :data="chartData"
      :aria-label="`Graphique montrant les extras sélectionnés par mois pour l'année ${year}`"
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
