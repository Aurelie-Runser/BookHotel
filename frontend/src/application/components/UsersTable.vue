<script setup lang="ts">
import {
  GetUsersAdmin,
  UpdateUsersAdmin,
} from "@/domain/services/adminService";
import { computed, onMounted, ref } from "vue";
import type {
  UserAdminDtoExtand,
  UserAdminDto,
} from "@/domain/models/adminModels";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";
import ToastComp from "@/application/components/ToastComp.vue";

const loading = ref<boolean>(false);

const users = ref<UserAdminDtoExtand[]>([]);
const originalUsers = ref<UserAdminDtoExtand[]>([]);
const roles = ref<string[]>([]);

onMounted(async () => {
  loading.value = true;

  try {
    const response = await GetUsersAdmin();
    users.value = response.users;
    // eslint-disable-next-line sonarjs/prefer-string-replace-all
    originalUsers.value = JSON.parse(JSON.stringify(users.value));
    roles.value = response.roles;
  } catch (error: any) {
    showToastMessage(
      "Échec de la récupération des utilisateurs et/ou des rôles",
      "error"
    );
  }

  loading.value = false;
});

const isChange = computed(() => {
  return JSON.stringify(users.value) !== JSON.stringify(originalUsers.value);
});

const isRowChanged = (user: UserAdminDtoExtand, index: number) => {
  return user.userRoleName !== originalUsers.value[index]?.userRoleName;
};

const updateForm = async () => {
  loading.value = true;

  try {
    if (originalUsers.value.length == 0) {
      showToastMessage("Aucun changement à sauvegarder.", 'error');
      loading.value = false;
      return
    }

    // n'envoie que les users modifiés au back
    const changedUsers: UserAdminDto[] = users.value
      .filter(
        (user, i) => user.userRoleName !== originalUsers.value[i]?.userRoleName
      )
      .map((u) => ({
        userId: u.userId,
        userRoleName: u.userRoleName,
      }));

    if (changedUsers.length === 0) {
      showToastMessage("Aucun changement à sauvegarder.", 'error');
    } else {
      await UpdateUsersAdmin(changedUsers);
      showToastMessage("Utilisateurs mises à jours avec succès", "success");
      // eslint-disable-next-line sonarjs/prefer-string-replace-all
      originalUsers.value = JSON.parse(JSON.stringify(users.value));
    }
  } catch (err: any) {
    showToastMessage("Erreur lors de l'enregistrement des modifications.", "error");
  }

  loading.value = false;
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
  <section class="bg-white/95 backdrop-blur rounded-2xl border border-white/70 shadow-sm">
    <div v-if="loading && (!users || !roles)" class="flex items-center justify-center py-10">
      <LoadIcon />
    </div>

    <div v-else-if="users && roles" class="px-4 py-4 space-y-4">
      <div class="flex flex-wrap items-center justify-between gap-2">
        <div class="text-xs text-gray-500">
          {{ users.length }} utilisateur{{ users.length > 1 ? 's' : '' }}
        </div>
        <button
          @click="updateForm"
          :disabled="loading || !isChange"
          class="inline-flex items-center gap-2 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white shadow-sm hover:bg-blue-700 hover:shadow-md transition disabled:opacity-60 disabled:cursor-not-allowed"
        >
          {{ loading ? 'Enregistrement...' : 'Mettre à jour les rôles' }}
        </button>
      </div>

      <div class="overflow-x-auto">
        <table class="w-full text-sm">
          <thead class="bg-slate-50/80 border-b border-slate-200">
            <tr>
              <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Id</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Prénom Nom</th>
              <th class="px-4 py-3 text-left text-xs font-semibold text-slate-600">Rôle</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100 bg-white/80">
            <tr
              v-for="(user, index) in users"
              :key="user.userId"
              :class="[
                'hover:bg-blue-50/40 transition',
                isRowChanged(user, index) ? 'bg-blue-50/40' : ''
              ]"
            >
              <td class="px-4 py-3 text-xs text-gray-500">
                {{ user.userId }}
              </td>
              <td class="px-4 py-3 text-sm font-medium text-gray-900">
                {{ user.userFirstname }} {{ user.userLastname }}
              </td>
              <td class="px-4 py-3">
                <select
                  v-model="user.userRoleName"
                  name="userRole"
                  id="userRole"
                  class="min-w-[160px] rounded-lg border border-gray-200 bg-white px-3 py-1.5 text-xs text-gray-800 shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
                >
                  <option
                    v-for="(role, index) in roles"
                    :key="index"
                    :value="role"
                  >
                    {{ role }}
                  </option>
                </select>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <div v-else class="px-4 py-8 text-center text-gray-500 text-sm">
      Aucun utilisateur à afficher.
      <br/> Vous êtes le seul utilisateur de la plateforme.
    </div>

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />
  </section>
</template>
