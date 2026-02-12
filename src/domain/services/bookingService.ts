import apiClient from '@/infrastructure/utils/apiClient';
import type { CreateBookingDto } from '../models/bookingModels';

export const bookingService = {
  async create(data: CreateBookingDto): Promise<any> {
    const response = await apiClient.post('/booking', data);
    return response.data;
  }
};
