<script setup lang="ts">
import { ref, onMounted } from "vue"
import type { WhenBooking, RoomsBooked } from '@/domain/models/Analyses/WhenBookingModels'
import { GetWhenBooking } from "@/domain/services/analysesService"
import LoadIcon from "@/application/components/icons/LoadIcon.vue"
import ToastComp from "@/application/components/ToastComp.vue"

const loading = ref<boolean>(false)

const dataAlreadyLoaded = ref<WhenBooking[]>([])

const year = ref<number | null>(null)
const month = ref<number | null>(null)
const roomsBooked = ref<RoomsBooked[] | null>([])

const alreadyData = () => {
  return dataAlreadyLoaded.value.find(d => d.year == year.value && d.month == month.value)
}

const fetchWhenBooking = async () => {
  loading.value = true

  const cached = alreadyData()

  if (cached) {
    roomsBooked.value = cached.roomsBooked
  } else {

    try {
      const response = await GetWhenBooking(year.value, month.value)
      dataAlreadyLoaded.value.push(response)
      year.value = response.year
      month.value = response.month
      roomsBooked.value = response.roomsBooked
    } catch (error) {
      showToastMessage("Échec de la récupération des données.", "error")
    }
  }

  loading.value = false
}


onMounted(fetchWhenBooking)


// Gestion Notification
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
    <section>
        <h1 class="title">Liste des Jours Réservés / Chambre / Mois</h1>

        <form>
            <label for="year-select" class="sr-only">Année sélectionné&nbsp:</label>
            <select name="year" id="year-select" v-model="year" @change="fetchWhenBooking">
                <option value="">--Année actuelle--</option>
                <option value="2023">2023</option>
                <option value="2024">2024</option>
                <option value="2025">2025</option>
                <option value="2026">2026</option>
                <option value="2027">2027</option>
                <option value="2028">2028</option>
            </select>
            
            <label for="year-select" class="sr-only">Mois sélectionné&nbsp:</label>
            <select name="month" id="month-select" v-model="month" @change="fetchWhenBooking">
                <option value="">--Mois actuelle--</option>
                <option value="1">Janvier</option>
                <option value="2">Février</option>
                <option value="3">Mars</option>
                <option value="4">Avril</option>
                <option value="5">Mai</option>
                <option value="6">Juin</option>
                <option value="7">Juillet</option>
                <option value="8">Aout</option>
                <option value="9">Septembre</option>
                <option value="10">Octobre</option>
                <option value="11">Novembre</option>
                <option value="12">Décembre</option>
            </select>
        </form>

        <div v-if="loading">
            <LoadIcon/>
        </div>
    
        <div v-else-if="year && month">

            <p>year :  {{ year }}</p>
            <p>month :  {{ month }}</p>
            <p>roomsBooked : <pre>{{ roomsBooked }}</pre></p>
        </div>

        <ToastComp
            :show="showToast"
            :message="toastMessage"
            :type="toastType"
            @close="showToast = false"
        />
    </section>
</template>