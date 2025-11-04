import apiClient from '@/infrastructure/utils/apiClient'
import type { AdminDto, UserAdminDto } from '@/domain/models/adminModels'

export async function GetUsersAdmin(): Promise<AdminDto[]> {
  try {
    const response = await apiClient.get('/admin/users/')

    return response.data
  } catch (error) {
    console.error(
      "Erreur lors de l'identification de l'utilisateur conneté :",
      error,
    )
    throw (
      "Erreur lors de l'identification de l'utilisateur conneté"
    )
  }
}

export async function UpdateUsersAdmin(users: UserAdminDto[]) {
  console.log(users)
  try {
    const response = await apiClient.put('/admin/users', users)
    return response.data.message
  } catch (error) {
    console.error('Erreur lors de la modification des rôles :', error)
    throw (
      'Erreur lors de la modififcation des rôles'
    )
  }
}