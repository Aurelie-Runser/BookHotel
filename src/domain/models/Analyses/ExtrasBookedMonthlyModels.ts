export interface ExtrasBookedMonthlyResponse {
  year: number;
  extrasMonthly: ExtraBookedMonthly[] | null;
}

export interface ExtraBookedMonthly {
  extraId: number;
  extraName: string;
  months: MonthOfExtrasBooked[];
}

export interface MonthOfExtrasBooked {
  month: number;
  selectedCount: number;
}
