export interface RevenueMonthly {
  year: number | null;
  month: number | null;
  rooms: RoomRevenueMonthly[];
}

export interface RoomRevenueMonthly {
  RoomName: string;
  Revenue: number;
  Days: number;
}