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
const roles = ref<string[]>();

onMounted(async () => {
  loading.value = true;

  try {
    const response = await GetUsersAdmin();
    users.value = response.users;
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
  if (!users.value || !originalUsers.value) return false;
  return users.value.some((user, i) => user.userRoleName !== originalUsers.value[i]?.userRoleName);
});

const isRowChanged = (user: UserAdminDtoExtand, index: number) => {
  return user.userRoleName !== originalUsers.value[index]?.userRoleName;
};

const updateForm = async () => {
  loading.value = true;

  try {
    if (originalUsers.value.length == 0) {
      showToastMessage("Aucun changement à sauvegarder.", 'error');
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
  <section>

    <div v-if="loading && (!users || !roles)">
      <LoadIcon/>
    </div>
    
    <div v-else-if="users && roles">
      <button @click="updateForm" class="btn btn-green my-4" :disabled="loading || !isChange">
        {{ loading ? 'Enregistrement...' : 'Mettre à jour les rôles' }}
      </button>

      <div class="table-container">
        <div class="table-wrapper">
          <table class="table-base">
            <thead class="table-head">
              <tr>
                <th>Id</th>
                <th>Prénom Nom</th>
                <th>Rôle</th>
              </tr>
            </thead>
            <tbody class="table-body">
              <tr
                v-for="(user, index) in users"
                :key="user.userId"
                :class="[
                  'table-row',
                  isRowChanged(user, index) ? 'table-row--editing' : ''
                ]"
              >
                <td class="table-cell">{{ user.userId }}</td>
                <td class="table-cell">
                  {{ user.userFirstname }} {{ user.userLastname }}
                </td>
                <td class="table-cell">
                  <select
                    v-model="user.userRoleName"
                    name="userRole"
                    id="userRole"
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
    </div>

    <ToastComp
      :show="showToast"
      :message="toastMessage"
      :type="toastType"
      @close="showToast = false"
    />
  </section>
</template>
