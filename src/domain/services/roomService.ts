import apiClient from '@/infrastructure/utils/apiClient';
import type { Room, CreateRoomDto, UpdateRoomDto } from '../models/roomModels';

export const roomService = {
  async getAll(admin: boolean = false): Promise<Room[]> {
    const params = admin ? { admin: true } : {};
    const response = await apiClient.get<Room[]>('/api/room', { params });
    return response.data;
  },

  async getById(id: number, admin: boolean = false): Promise<Room> {
    const params = admin ? { admin: true } : {};
    const response = await apiClient.get<Room>(`/api/room/${id}`, { params });
    return response.data;
  },

  async create(data: CreateRoomDto): Promise<any> {
    const response = await apiClient.post('/api/room', data);
    return response.data;
  },

  async update(id: number, data: UpdateRoomDto): Promise<any> {
    const response = await apiClient.put(`/api/room/${id}`, data);
    return response.data;
  },

  async delete(id: number): Promise<any> {
    const response = await apiClient.delete(`/api/room/${id}`);
    return response.data;
  },

  async bulkDelete(ids: number[]): Promise<void> {
    const promises = ids.map(id => this.delete(id));
    await Promise.all(promises);
  }
};
