<script setup lang="ts">
import { onMounted, ref } from "vue";
import { useRouter } from "vue-router";
import type { UserUpdateDto } from "@/domain/models/userModels";
import { GetProfil, UpdateUser, DeleteUser } from "@/domain/services/userService";
import MessageComp from "@/application/components/MessageComp.vue";
import LogoutFunction from "@/application/composables/LogoutFunction.ts";

const router = useRouter()

const user = ref<UserUpdateDto>();
const logSuccess = ref<string>("");
const logError = ref<string>("");
const loading = ref<boolean>(false)

onMounted(async () => {
  logError.value = "";

  try {
    const response = await GetProfil();
    user.value = {
      ...response,
      userPassword: undefined
    };

  } catch (error: any) {
    logError.value =
      error?.message || "Échec de la récupération de votre profil. Vous allez être redirigé sur la page de connexion.";
      setTimeout(function(){
          LogoutFunction(router)
        }, 5000
      )
  }
});

const submitForm = async () => {
  logError.value = ''
  logSuccess.value = ''
  loading.value = true

  try {
    if (user.value?.userPassword?.length == 0)
      user.value.userPassword = undefined
    
    await UpdateUser(user.value!)
    logSuccess.value = "compte bien mis à jour"
  } catch (err: any) {
    logError.value = err?.message || 'Échec de la modification.'
  }

  loading.value = false
}

const deleteForm = async () => {
  try{
    await DeleteUser()
    LogoutFunction(router)
  } catch (err: any) {
    logError.value = err?.message || 'Échec de la suppression.'
  }
}
</script>

<template>
  <main class="flex flex-col items-center mt-10">
    <h1 class="text-2xl font-semibold mb-6">Profil</h1>

    <div v-if="logError.length > 0">
      <MessageComp :message="logError" type="error" />
    </div>

    <div v-if="user">
      <form
        @submit.prevent="submitForm"
        class="flex flex-col w-80 mx-auto gap-4"
      >
        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Prénom</label>
          <input
            type="text"
            id="userFirstname"
            v-model="user.userFirstname"
            required
            minlength="2"
            maxlength="20"
            class="border rounded-md p-2"
          />
        </div>
        
        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Nom de famille</label>
          <input
            type="text"
            id="userLastname"
            v-model="user.userLastname"
            required
            minlength="2"
            maxlength="20"
            class="border rounded-md p-2"
          />
        </div>

        <div class="flex flex-col">
          <label for="Email" class="mb-1 font-medium">Email</label>
          <input
            type="email"
            id="userEmail"
            v-model="user.userEmail"
            required
            class="border rounded-md p-2"
          />
        </div>

        <div class="flex flex-col">
          <label for="Password" class="mb-1 font-medium">Mot de passe</label>
          <input
            type="password"
            id="userPassword"
            v-model="user.userPassword"
            minlength="3"
            maxlength="20"
            class="border rounded-md p-2"
          />
        </div>

        <button
          v-if="!loading"
          type="submit"
          class="p-3 bg-blue-500 text-white rounded-md hover:bg-blue-600 transition"
        >
          Modifier mon compte
        </button>

        <LoadIcon v-else />

        <div v-if="logError.length > 0">
          <MessageComp :message="logError" type="error" />
        </div>

        <div v-else-if="logSuccess.length > 0">
          <MessageComp :message="logSuccess" type="success" />
        </div>
      </form>
    </div>

    <LoadIcon v-else-if="loading"/>

    <button @click="LogoutFunction(router)">
      Je me déconnecte
    </button>

    <button @click="deleteForm">
      Je supprime mon compte
    </button>
  </main>
</template>
