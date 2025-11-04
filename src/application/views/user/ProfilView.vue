<script setup lang="ts">
import { onMounted, ref, toRaw } from "vue";
import { useRouter } from "vue-router";
import type { UserUpdateDto } from "@/domain/models/userModels";
import {
  GetProfil,
  UpdateUser,
  DeleteUser,
} from "@/domain/services/userService";
import LogoutFunction from "@/application/composables/LogoutFunction.ts";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";
import UserForm from "@/application/components/UserForm.vue";
import ToastComp from "@/application/components/ToastComp.vue";

const router = useRouter();

const originalUser = ref<UserUpdateDto>({
  userLastname: "",
  userFirstname: "",
  userEmail: "",
});

const user = ref<UserUpdateDto>({
  userLastname: "",
  userFirstname: "",
  userEmail: "",
});

const loading = ref<boolean>(false);

onMounted(async () => {
  loading.value = true;

  try {
    const response = await GetProfil();
    user.value = {
      ...response,
      userPassword: undefined,
    };
    originalUser.value = JSON.parse(JSON.stringify(toRaw(user.value)));
  } catch (error: any) {
    showToastMessage(
      "Échec de la récupération de votre profil. Vous allez être redirigé sur la page de connexion.",
      "error"
    );
    setTimeout(function () {
      LogoutFunction(router);
    }, 5000);
  }
  loading.value = false;
});

const updateForm = async () => {
  const original = JSON.stringify(toRaw(originalUser.value));
  const current = JSON.stringify(toRaw(user.value));

  if (original !== current) {
    loading.value = true;

    try {
      if (user.value?.userPassword?.length == 0)
        user.value.userPassword = undefined;

      await UpdateUser(toRaw(user.value));
      showToastMessage("Compte bien mis à jour", "success");

      originalUser.value = JSON.parse(JSON.stringify(toRaw(user.value)));
    } catch (err: any) {
      showToastMessage("Échec de la modification.", "error");
    }

    loading.value = false;
  } else {
    showToastMessage("Rien à modifier.", "error");
  }
};

const deleteForm = async () => {
  if (confirm(`Êtes-vous sûr de vouloir supprimer votre compte ?`)) {
    try {
      await DeleteUser();
      LogoutFunction(router);
    } catch (err: any) {
      showToastMessage("Échec de la suppression de votre compte.", "error");
    }
  }
};

const showToast = ref(false);
const toastMessage = ref("");
const toastType = ref<"success" | "error">("success");

const showToastMessage = (message: string, type: "success" | "error") => {
  toastMessage.value = message;
  toastType.value = type;
  showToast.value = true;
  setTimeout(() => {
    showToast.value = false;
  }, 3000);
};
</script>

<template>
  <main>
    <h1 class="title">Votre Profil</h1>

    <LoadIcon v-if="loading" />

    <div v-else-if="user.userLastname">
      <div>
        <UserForm
          v-model="user"
          submitText="Modifier mon compte"
          :loading="loading"
          @submit="updateForm"
        />
      </div>

      <button
        @click="LogoutFunction(router)"
        class="btn btn-orange w-80 py-4 mt-8 mb-4"
      >
        Je me déconnecte
      </button>

      <button @click="deleteForm" class="btn btn-black w-80">
        Je supprime mon compte
      </button>
    </div>

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />
  </main>
</template>
