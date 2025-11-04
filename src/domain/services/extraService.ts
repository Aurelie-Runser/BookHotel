import apiClient from '@/infrastructure/utils/apiClient';
import type { Extra, CreateExtraDto, UpdateExtraDto } from '../models/extraModels';

const BASE_URL = 'http://localhost:5005';

export const extraService = {
  async getAll(): Promise<Extra[]> {
    const response = await apiClient.get<Extra[]>(`${BASE_URL}/extra`);
    return response.data;
  },

  async create(data: CreateExtraDto): Promise<Extra> {
    const response = await apiClient.post<Extra>(`${BASE_URL}/extra`, data);
    return response.data;
  },

  async update(id: number, data: UpdateExtraDto): Promise<Extra> {
    const response = await apiClient.put<Extra>(`${BASE_URL}/extra/${id}`, data);
    return response.data;
  },

  async delete(id: number): Promise<void> {
    await apiClient.delete(`${BASE_URL}/extra/${id}`);
  },

  async bulkUpdate(updates: Array<{ id: number; data: UpdateExtraDto }>): Promise<Extra[]> {
    const promises = updates.map(({ id, data }) => this.update(id, data));
    return Promise.all(promises);
  },

  async bulkDelete(ids: number[]): Promise<void> {
    const promises = ids.map(id => this.delete(id));
    await Promise.all(promises);
  }
};

