import apiClient from '@/infrastructure/utils/apiClient'
import type { RevenueMonthly } from '@/domain/models/Analyses/RevenuesMonthlyModels'
import type { RoomsBookedMonthly } from '@/domain/models/Analyses/RoomsBookedMonthlyModels'
import type { ExtrasSelectedMonthly } from '@/domain/models/Analyses/ExtrasSelectedMonthlyModels'

export async function GetRevenuesMonthly(year: number | null): Promise<RevenueMonthly> {
  try {
    const response = await apiClient.get('/analyses/revenues-monthly/', { params: {year} })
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

export async function GetRoomsBookedMonthly(year: number | null): Promise<RoomsBookedMonthly> {
  try {
    const response = await apiClient.get('/analyses/rooms-booked-monthly/', { params: {year} })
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

export async function GetExtrasAveragedMonthly(year: number | null): Promise<ExtrasSelectedMonthly> {
  try {
    const response = await apiClient.get('/analyses/extras-selected-monthly/', { params: {year} })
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