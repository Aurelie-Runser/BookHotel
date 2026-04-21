import apiClient from '@/infrastructure/utils/apiClient';
import type { CreateBookingDto, BookingCheckoutResponse, BookingConfirmation, BookingListItem, BookingDetail, BookingUpdateDto } from '../models/bookingModels';

export const bookingService = {
  async createBooking(data: CreateBookingDto): Promise<BookingCheckoutResponse> {
    const response = await apiClient.post<BookingCheckoutResponse>('/booking', data);
    return response.data;
  },

  async confirmBooking(sessionId: string): Promise<BookingConfirmation> {
    const response = await apiClient.get<BookingConfirmation>(`/booking/confirm`, {
      params: { session_id: sessionId }
    });
    return response.data;
  },

  async getByUser(): Promise<BookingListItem[]> {
    const response = await apiClient.get('/booking/user');
    return Array.isArray(response.data) ? response.data.sort((a, b) => b.bookingId - a.bookingId) : [];
  },

  async delete(bookingId: number): Promise<void> {
    await apiClient.delete(`/booking/${bookingId}`);
  },

  async getById(bookingId: number): Promise<BookingDetail> {
    const response = await apiClient.get(`/booking/${bookingId}`);
    return response.data as BookingDetail;
  },

  async update(data: BookingUpdateDto): Promise<void> {
    await apiClient.put(`/booking`, data);
  }
};
