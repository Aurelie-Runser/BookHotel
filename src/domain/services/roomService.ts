import apiClient from '@/infrastructure/utils/apiClient';
import type { Room, CreateRoomDto, UpdateRoomDto } from '../models/roomModels';

export const roomService = {
  async getAll(): Promise<Room[]> {
    const response = await apiClient.get<Room[]>('/room');
    return response.data;
  },

  async getById(id: number): Promise<Room> {
    const response = await apiClient.get<Room>(`/room/${id}`);
    return response.data;
  },

  async create(data: CreateRoomDto): Promise<Room> {
    const response = await apiClient.post<Room>('/room', data);
    return response.data;
  },

  async update(id: number, data: UpdateRoomDto): Promise<Room> {
    const response = await apiClient.put<Room>(`/room/${id}`, data);
    return response.data;
  },

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/room/${id}`);
  },

  async bulkDelete(ids: number[]): Promise<void> {
    const promises = ids.map(id => this.delete(id));
    await Promise.all(promises);
  }
};
