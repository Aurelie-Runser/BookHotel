export interface CreateBookingDto {
  bookingStartDate: string;
  bookingEndDate: string;
  bookingRoomId: number;
  extrasId: number[];
}
