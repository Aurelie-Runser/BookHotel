import apiClient from '@/infrastructure/utils/apiClient';
import type { CreateBookingDto, BookingListItem, BookingDetail, BookingUpdateDto } from '../models/bookingModels';

export const bookingService = {
  async create(data: CreateBookingDto): Promise<any> {
    const response = await apiClient.post('/booking', data);
    return response.data;
  },

  async getByUser(): Promise<BookingListItem[]> {
    const response = await apiClient.get('/booking/user');
    // Récupérer de la plus récente à la plus ancienne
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
