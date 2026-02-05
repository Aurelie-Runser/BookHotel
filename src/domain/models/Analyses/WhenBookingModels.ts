export interface WhenBooking {
  year: number | null;
  roomsWeeks: RoomsWeeks[];
}

export interface RoomsWeeks {
  roomName: string;
  weeks: WeekBooking[];
}

export interface WeekBooking {
  weekNumber: number;
  bookedDays: number;
}