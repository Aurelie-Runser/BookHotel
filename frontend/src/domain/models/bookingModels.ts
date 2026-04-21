export interface CreateBookingDto {
  bookingStartDate: string;
  bookingEndDate: string;
  bookingRoomId: number;
  extrasId: number[];
}

export interface BookingCheckoutResponse {
  checkoutUrl: string;
  sessionId: string;
}

export interface BookingConfirmation {
  bookingId: number;
  bookingStartDate: string;
  bookingEndDate: string;
  bookingRoomName: string;
  bookingTotalPrice: number;
  bookingPaymentStatus: string;
}

export interface BookingListItem {
  bookingId: number;
  bookingStartDate: string;
  bookingEndDate: string;
  bookingUserName: string;
  bookingRoomName: string;
  bookingExtrasNbr: number;
}

export interface BookingDetail {
  bookingId: number;
  bookingStartDate: string;
  bookingEndDate: string;
  bookingUserName: string;
  bookingRoomName: string;
  bookingExtras?: {
    extraId: number | null;
    extraName: string;
    extraDescription: string;
    extraPrice: number;
  }[] | null;
}

export interface BookingUpdateDto {
  bookingId: number;
  extrasId?: number[] | null;
}
