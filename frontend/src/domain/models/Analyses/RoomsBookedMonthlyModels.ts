export interface RoomsBookedMonthly {
  year: number | null;
  roomsMonthly: RoomMonthlyDto[];
}

export interface RoomMonthlyDto {
  roomName: string;
  months: MonthBooking[];
}

export interface MonthBooking {
  month: number;
  bookedDays: number;
}