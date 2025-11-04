<script setup lang="ts">
import { GetUsersAdmin, UpdateUsersAdmin } from "@/domain/services/adminService";
import { onMounted, ref } from "vue";
import type { UserAdminDtoExtand, UserAdminDto, Role } from "@/domain/models/adminModels";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";
import MessageComp from "@/application/components/MessageComp.vue";

const logSuccess = ref<string>("");
const logError = ref<string>("");
const loading = ref<boolean>(false);

const users = ref<UserAdminDtoExtand[]>([])
const originalUsers = ref<UserAdminDtoExtand[]>([])
const roles = ref<Role[]>();

onMounted(async () => {
  logError.value = "";
  loading.value = true;

  try {
    const response = await GetUsersAdmin();
    users.value = response.users;
    originalUsers.value = JSON.parse(JSON.stringify(users.value))
    roles.value = response.roles;
  } catch (error: any) {
    logError.value =
      error?.message || "Échec de la récupération des utilisateurs et/ou des rôles.";
  }

  loading.value = false
});

const updateForm = async () => {
  loading.value = true;

  try{

    // n'envoie que les users modifiés au back
    const changedUsers: UserAdminDto[] = users.value
      .filter((user, i) => user.userRoleId !== originalUsers.value[i].userRoleId)
      .map((u) => ({
        userId: u.userId,
        userRoleId: u.userRoleId,
      }))

    if (changedUsers.length === 0) {
      logSuccess.value = "Aucun changement à sauvegarder."
    } else {
      await UpdateUsersAdmin(changedUsers)
      logSuccess.value = "Mise à jour réussie"
      originalUsers.value = JSON.parse(JSON.stringify(users.value))
    }

  } catch (err: any) {
    logError.value = err?.message || 'Échec de la suppression.'
  }

  loading.value = false;
}


</script>

<template>
  <section>
    <h2>Liste des Utilisateurs</h2>

    <div v-if="users != undefined || roles != undefined">
      <button @click="updateForm">Sauvegarder</button>
      
      <table class="border-collapse border border-gray-300 w-full">
        <thead>
          <tr class="bg-gray-200">
            <th class="border border-gray-300 p-2">Id</th>
            <th class="border border-gray-300 p-2">Prénom / Nom</th>
            <th class="border border-gray-300 p-2">Rôle</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="user in users" :key="user.userId" class="hover:bg-gray-100">
            <td class="border border-gray-300 p-2">{{ user.userId }}</td>
            <td class="border border-gray-300 p-2">
              {{ user.userFirstname }} / {{ user.userLastname }}
            </td>
            <td class="border border-gray-300 p-2">
              <select v-model="user.userRoleId" name="userRole" id="userRole">
                  <option
                      v-for="role in roles"
                      :key="role.roleId"
                      :value="role.roleId"
                  >
                      {{ role.roleName }}
                  </option>
            </select>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <LoadIcon v-if="loading"/>

    <div v-else-if="logError.length > 0">
      <MessageComp :message="logError" type="error" />
    </div>

    <div v-else-if="logSuccess.length > 0">
      <MessageComp :message="logSuccess" type="success" />
    </div>

  </section>
</template>
