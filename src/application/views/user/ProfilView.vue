<script setup lang="ts">
import { onMounted, ref } from "vue";
import { useRouter } from "vue-router";
import type { UserUpdateDto } from "@/domain/models/userModels";
import { GetProfil, UpdateUser, DeleteUser } from "@/domain/services/userService";
import LogoutFunction from "@/application/composables/LogoutFunction.ts";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";
import UserForm from "@/application/components/UserForm.vue";
import UsersTable from "@/application/components/UsersTable.vue";

const router = useRouter()

const user = ref<UserUpdateDto>({
  userLastname: "",
  userFirstname: "",
  userEmail: ""
});
const logSuccess = ref<string>("");
const logError = ref<string>("");
const loading = ref<boolean>(false)

onMounted(async () => {
  loading.value = true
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
  loading.value = false
});

const submitForm = async () => {
  logError.value = ''
  logSuccess.value = ''
  loading.value = true

  try {
    if (user.value?.userPassword?.length == 0)
      user.value.userPassword = undefined
    
    await UpdateUser(user.value)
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

    <div v-if="user.userLastname">
      <UserForm
        v-model="user"
        submitText="Modifier mon compte"
        :loading="loading"
        :errorMessage="logError"
        :successMessage="logSuccess"
        @submit="submitForm"
      />
    </div>

    <LoadIcon v-else-if="loading"/>

    <button @click="LogoutFunction(router)">
      Je me déconnecte
    </button>

    <button @click="deleteForm">
      Je supprime mon compte
    </button>

    <br/>
    <hr/>
    <br/>

    <UsersTable/>
  </main>
</template>
