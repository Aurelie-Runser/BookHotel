export interface CreateBookingDto {
  bookingStartDate: string
  bookingEndDate: string
  bookingRoomId: number
  extrasId?: number[]
}

export interface BookingCheckoutResponse {
  checkoutUrl: string
  sessionId: string
}

export interface BookingConfirmation {
  bookingId: number
  bookingStartDate: string
  bookingEndDate: string
  bookingRoomName: string
  bookingTotalPrice: number
  bookingPaymentStatus: string
}
