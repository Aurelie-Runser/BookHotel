<script setup lang="ts">
import { GetRooms } from '@/domain/services/roomService'
import { onMounted, ref } from 'vue'

const listRooms = ref<string>("")

onMounted(async () => {
  try {
    listRooms.value = await GetRooms()
  } catch (error) {
    console.error('Erreur :', error)
  }
})
</script>

<template>
    <main>
        <h1 class="title">Liste des Chambres</h1>

        <p>{{ listRooms }}</p>
    </main>
</template>