import apiClient from '@/infrastructure/utils/apiClient'
import type { AxiosError } from 'axios'
import type { RevenueMonthly } from '@/domain/models/Analyses/RevenuesMonthlyModels'
import type { RoomsBookedMonthly } from '@/domain/models/Analyses/RoomsBookedMonthlyModels'
import type { ExtrasSelectedMonthly } from '@/domain/models/Analyses/ExtrasSelectedMonthlyModels'
import type { ExtrasBookedMonthlyResponse } from '@/domain/models/Analyses/ExtrasBookedMonthlyModels'
import type { AllAnalysesResponse } from '@/domain/models/Analyses/AllAnalysesModels'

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

export async function GetExtrasBookedMonthly(year: number | null): Promise<ExtrasBookedMonthlyResponse> {
  try {
    const response = await apiClient.get('/analyses/extras-booked-monthly/', { params: {year} })
    return response.data
  } catch (error) {
    const axiosError = error as AxiosError
    if (axiosError.response?.status === 404) {
      return {
        year: year ?? new Date().getFullYear(),
        extrasMonthly: null,
      }
    }

    console.error(
      "Erreur lors de la récupération des données :",
      error,
    )
    throw (
      "Erreur lors de la récupération des données"
    )
  }
}

export async function GetAllAnalyses(year: number): Promise<AllAnalysesResponse> {
  try {
    const response = await apiClient.get('/analyses/all', { params: { year } })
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