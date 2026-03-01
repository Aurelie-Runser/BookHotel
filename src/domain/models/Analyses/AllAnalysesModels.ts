import type { RevenueModel } from './RevenuesMonthlyModels'
import type { RoomMonthlyDto } from './RoomsBookedMonthlyModels'
import type { ExtrasSelected } from './ExtrasSelectedMonthlyModels'
import type { ExtraBookedMonthly } from './ExtrasBookedMonthlyModels'

export interface AllAnalysesResponse {
  year: number
  revenues: RevenueModel[] | null
  roomsBooked: RoomMonthlyDto[] | null
  extrasSelected: ExtrasSelected[] | null
  extrasBooked: ExtraBookedMonthly[] | null
}
