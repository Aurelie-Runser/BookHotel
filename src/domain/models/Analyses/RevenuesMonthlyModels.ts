export interface RevenueMonthly {
  year: number | null;
  revenues: RevenueModel[];
}

export interface RevenueModel {
  month: number;
  revenue: number;
}