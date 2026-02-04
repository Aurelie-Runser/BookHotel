export interface WhenBooking {
  year: number | null;
  month: number | null;
  roomsBooked: RoomsBooked[];
}

export interface RoomsBooked {
  RoomName: string;
  BookingsDates: BookingsOfRooms[];
}

export interface BookingsOfRooms {
  BookingStartDate: Date;
  BookingEndDate: Date;
}