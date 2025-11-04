<script setup lang="ts">
import { GetUsersAdmin } from "@/domain/services/adminService";
import { onMounted, ref } from "vue";
import type { UserAdminDto } from "@/domain/models/userModels";
import type { Role } from "@/domain/models/adminModels";
import LoadIcon from "@/application/components/icons/LoadIcon.vue";


const logSuccess = ref<string>("");
const logError = ref<string>("");
const loading = ref<boolean>(false);

const users = ref<UserAdminDto[]>();
const roles = ref<Role[]>();

onMounted(async () => {
  logError.value = "";
  loading.value = true;

  try {
    const response = await GetUsersAdmin();
    users.value = response.users;
    roles.value = response.roles;
  } catch (error: any) {
    logError.value =
      error?.message || "Échec de la récupération des utilisateurs et/ou des rôles.";
  }

  loading.value = false
});
</script>

<template>
  <section>
    <h2>Liste des Utilisateurs</h2>

    <div v-if="users != undefined || roles != undefined">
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

    <LoadIcon v-else-if="loading"/>

    <div v-else-if="logError.length > 0">
      <MessageComp :message="logError" type="error" />
    </div>

  </section>
</template>
