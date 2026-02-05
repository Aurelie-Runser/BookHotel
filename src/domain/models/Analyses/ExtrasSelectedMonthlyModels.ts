export interface ExtrasSelectedMonthly {
  year: number | null;
  extras: ExtrasSelected[];
}

export interface ExtrasSelected {
  month: number;
  nbrSelected: number;
}