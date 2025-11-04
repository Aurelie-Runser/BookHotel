import apiClient from '@/infrastructure/utils/apiClient'
import type { AdminDto } from '@/domain/models/adminModels'

export async function GetUsersAdmin(): Promise<AdminDto> {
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