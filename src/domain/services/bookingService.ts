import apiClient from '@/infrastructure/utils/apiClient'
import type { CreateBookingDto, BookingCheckoutResponse, BookingConfirmation } from '../models/bookingModels'

export const bookingService = {
  async createBooking(data: CreateBookingDto): Promise<BookingCheckoutResponse> {
    const response = await apiClient.post<BookingCheckoutResponse>('/booking', data)
    return response.data
  },

  async confirmBooking(sessionId: string): Promise<BookingConfirmation> {
    const response = await apiClient.get<BookingConfirmation>(`/booking/confirm`, {
      params: { session_id: sessionId }
    })
    return response.data
  }
}
