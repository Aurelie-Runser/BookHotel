<script setup lang="ts">
import { ref } from "vue"
import ToastComp from "@/application/components/ToastComp.vue"
import { YEARS } from "@/application/composables/elementsChart"
import { GetRevenuesMonthly, GetRoomsBookedMonthly, GetExtrasAveragedMonthly, GetExtrasBookedMonthly } from "@/domain/services/analysesService"
import { buildAnalysesCsv } from "@/infrastructure/utils/csvExport"

const links = [
  { to: '/analyses/revenues-monthly', label: 'C.A Mensuel' },
  { to: '/analyses/room-booked-monhtly', label: 'Res. Chambres / Mensuel' },
  { to: '/analyses/extras-selected-monthly', label: 'Select. Extras / Mensuel' },
  { to: '/analyses/extras-booked-monthly', label: 'Detail Extras / Mensuel' },
]

const isMenuDashboardOpen = ref<boolean>(false)

function openDashbordMenu() {
  isMenuDashboardOpen.value = !isMenuDashboardOpen.value
}

const currentYear = new Date().getFullYear()
const exportYear = ref<number>(YEARS.includes(currentYear) ? currentYear : YEARS[0]!)
const isExporting = ref<boolean>(false)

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

const downloadCsv = (content: string, filename: string) => {
  const blob = new Blob([content], { type: "text/csv;charset=utf-8" })
  const url = URL.createObjectURL(blob)
  const link = document.createElement("a")
  link.href = url
  link.download = filename
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  URL.revokeObjectURL(url)
}

const handleExportCsv = async () => {
  isExporting.value = true

  try {
    const selectedYear = exportYear.value
    const [revenues, roomsBooked, extrasSelected, extrasBooked] = await Promise.all([
      GetRevenuesMonthly(selectedYear),
      GetRoomsBookedMonthly(selectedYear),
      GetExtrasAveragedMonthly(selectedYear),
      GetExtrasBookedMonthly(selectedYear),
    ])

    const csv = buildAnalysesCsv({
      year: selectedYear,
      revenues,
      roomsBooked,
      extrasSelected,
      extrasBooked,
    })

    downloadCsv(csv, `BookHotel-Analyses-${selectedYear}.csv`)
    showToastMessage("Export CSV termine.", "success")
  } catch (error) {
    showToastMessage("Echec de l'export CSV.", "error")
  } finally {
    isExporting.value = false
  }
}
</script>

<template>
  <main class="content flex gap-5">
    <aside class="menu-dashbord"
      :class="isMenuDashboardOpen ? 'menu-dashboard--open' : 'menu-dashboard--close'">

      <button class="menu-dashbord-toggle" @click="openDashbordMenu()" :aria-label="(isMenuDashboardOpen ? 'fermer' : 'ouvrir' ) + ' le menu du dashboard'">
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
          <path fill-rule="evenodd" d="M12 2.25c-5.385 0-9.75 4.365-9.75 9.75s4.365 9.75 9.75 9.75 9.75-4.365 9.75-9.75S17.385 2.25 12 2.25Zm.53 5.47a.75.75 0 0 0-1.06 0l-3 3a.75.75 0 1 0 1.06 1.06l1.72-1.72v5.69a.75.75 0 0 0 1.5 0v-5.69l1.72 1.72a.75.75 0 1 0 1.06-1.06l-3-3Z" clip-rule="evenodd" />
        </svg>

        <span>
          Menu Dashborad
        </span>
      </button>

      <nav>
        <ul>
          <li v-for="link in links" :key="link.label">
            <RouterLink :to="link.to" @click="openDashbordMenu()"
              class="btn btn-invert py-4 border-0 my-2 text-start"
              active-class="btn-nav-active">
              {{ link.label }}
            </RouterLink>
          </li>
        </ul>
      </nav>

      <div class="mt-4 pt-4 border-t border-blue-100 flex flex-col gap-2">
        <label for="export-year" class="text-sm font-medium text-slate-700">
          Année à exporter
        </label>
        <select
          id="export-year"
          v-model="exportYear"
          class="bg-white text-slate-900 border border-slate-300 rounded-md px-2 py-1"
        >
          <option v-for="year in YEARS" :key="year" :value="year" class="text-slate-900">{{ year }}</option>
        </select>

        <button
          type="button"
          class="w-full mt-1 inline-flex items-center justify-center gap-2 rounded-lg bg-blue-600 px-4 py-2.5 text-sm font-semibold text-white shadow-sm transition hover:bg-blue-700 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-blue-500 focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:bg-blue-300"
          :disabled="isExporting"
          :aria-busy="isExporting"
          :title="isExporting ? 'Export en cours' : 'Exporter les 3 tableaux au format CSV'"
          @click="handleExportCsv"
        >
          <svg
            v-if="isExporting"
            class="h-4 w-4 animate-spin"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <circle class="opacity-30" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="3" />
            <path class="opacity-90" d="M22 12a10 10 0 0 0-10-10" stroke="currentColor" stroke-width="3" stroke-linecap="round" />
          </svg>
          <svg
            v-else
            class="h-4 w-4"
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
          >
            <path d="M12 3v11m0 0 4-4m-4 4-4-4M5 17v2a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-2" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
          </svg>
          <span>{{ isExporting ? "Generation du fichier CSV..." : "Exporter les analyses (CSV)" }}</span>
        </button>
      </div>
    </aside>

    <RouterView />

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />
  </main>
</template>
