export interface WhenBooking {
  year: number | null;
  month: number | null;
  roomsBooked: RoomsBooked[];
}

export interface RoomsBooked {
  roomName: string;
  bookingsDates: BookingsOfRooms[];
}

export interface BookingsOfRooms {
  bookingStartDate: Date;
  bookingEndDate: Date;
}