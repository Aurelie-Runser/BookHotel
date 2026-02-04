import apiClient from '@/infrastructure/utils/apiClient'
import type { RevenueMonthly } from '@/domain/models/Analyses/RevenueMonthlyModels'
import type { WhenBooking } from '@/domain/models/Analyses/WhenBookingModels'

export async function GetRevenueMonthly(year: number | null, month: number | null): Promise<RevenueMonthly> {
  try {
    const response = await apiClient.get('/analyses/revenue-monthly/', { params: {year, month} })
    return response.data
  } catch (error) {
    console.error(
      "Erreur lors de la récupération des données :",
      error,
    )
    throw (
      "Erreur lors de la récupération des données"
    )
  }
}

export async function GetWhenBooking(year: number | null, month: number | null): Promise<WhenBooking> {
  try {
    const response = await apiClient.get('/analyses/when-booking/', { params: {year, month} })
    return response.data
  } catch (error) {
    console.error(
      "Erreur lors de la récupération des données :",
      error,
    )
    throw (
      "Erreur lors de la récupération des données"
    )
  }
}