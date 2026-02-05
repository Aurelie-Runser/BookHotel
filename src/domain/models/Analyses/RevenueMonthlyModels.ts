export interface RevenueMonthly {
  year: number | null;
  month: number | null;
  rooms: RoomRevenueMonthly[];
}

export interface RoomRevenueMonthly {
  roomName: string;
  revenue: number;
  days: number;
}