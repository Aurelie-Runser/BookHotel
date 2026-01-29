import apiClient from '@/infrastructure/utils/apiClient';
import type { Extra, CreateExtraDto, UpdateExtraDto, ExtraBatchUpdateDto } from '../models/extraModels';

export const extraService = {
  async getAll(): Promise<Extra[]> {
    const response = await apiClient.get<Extra[]>(`/api/extra`);
    return response.data;
  },

  async create(data: CreateExtraDto): Promise<any> {
    const response = await apiClient.post(`/api/extra`, data);
    return response.data;
  },

  async update(id: number, data: UpdateExtraDto): Promise<any> {
    const response = await apiClient.put(`/api/extra/${id}`, data);
    return response.data;
  },

  async delete(id: number): Promise<any> {
    const response = await apiClient.delete(`/api/extra/${id}`);
    return response.data;
  },

  async updateExtrasBatch(extras: ExtraBatchUpdateDto[]): Promise<void> {
    const response = await apiClient.put<void>(`/api/extra`, extras);
    return response.data;
  },

  async bulkUpdate(updates: Array<{ id: number; data: UpdateExtraDto }>): Promise<any[]> {
    const promises = updates.map(({ id, data }) => this.update(id, data));
    return Promise.all(promises);
  },

  async bulkDelete(ids: number[]): Promise<void> {
    const promises = ids.map(id => this.delete(id));
    await Promise.all(promises);
  }
};

