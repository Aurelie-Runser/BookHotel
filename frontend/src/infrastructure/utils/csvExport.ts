import type { AllAnalysesResponse } from "@/domain/models/Analyses/AllAnalysesModels"

const SEPARATOR = ";"

const escapeCsvValue = (value: string | number): string => {
  const stringValue = String(value)
  // eslint-disable-next-line sonarjs/prefer-string-replace-all
  const escaped = stringValue.replace(/"/g, "\"\"")
  const needsQuotes =
    escaped.includes(SEPARATOR) ||
    escaped.includes("\n") ||
    escaped.includes("\r") ||
    escaped.includes("\"")

  return needsQuotes ? `"${escaped}"` : escaped
}

const toCsvLine = (values: Array<string | number>): string => {
  return values.map((value) => escapeCsvValue(value)).join(SEPARATOR)
}

const formatGeneratedAt = (date: Date): string => {
  return new Intl.DateTimeFormat("fr-FR", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
    hour12: false,
  }).format(date)
}

const MONTH_NAMES = [
  "Janvier",
  "Fevrier",
  "Mars",
  "Avril",
  "Mai",
  "Juin",
  "Juillet",
  "Aout",
  "Septembre",
  "Octobre",
  "Novembre",
  "Decembre",
]

const monthNumberToName = (month: number): string => {
  return MONTH_NAMES[month - 1] ?? String(month)
}

const withBom = (lines: string[]): string => `\uFEFF${lines.join("\n")}\n`

export const buildAnalysesCsv = ({
  year,
  revenues,
  roomsBooked,
  extrasSelected,
  extrasBooked,
}: AllAnalysesResponse): string => {
  const generatedAt = formatGeneratedAt(new Date())
  const lines: string[] = []
  let totalRevenus = 0
  let totalJoursReserves = 0
  let totalExtrasSelectionnes = 0

  const rooms = roomsBooked ?? []
  const revenueItems = revenues ?? []
  const extrasSelectedItems = extrasSelected ?? []
  const extrasDetailed = extrasBooked ?? []

  lines.push(toCsvLine([`### RevenusEtReservationsMensuels (${year}) ###`]))
  const roomHeaders: string[] = ["Mois", "RevenusMensuels"]
  rooms.forEach((room) => {
    roomHeaders.push(room.roomName)
  })
  lines.push(toCsvLine(roomHeaders))

  const revenueByMonth = new Map<number, number>()
  revenueItems.forEach((item) => {
    revenueByMonth.set(item.month, item.revenue)
    totalRevenus += item.revenue
  })

  for (let month = 1; month <= 12; month += 1) {
    const monthRevenue = revenueByMonth.get(month) ?? 0
    const row: Array<string | number> = [monthNumberToName(month), `${monthRevenue} €`]

    rooms.forEach((room) => {
      const bookedDays = room.months.find((item) => item.month === month)?.bookedDays ?? 0
      row.push(`${bookedDays} j`)
      totalJoursReserves += bookedDays
    })

    lines.push(toCsvLine(row))
  }

  const totalsByRoom: Array<string | number> = ["TotalParChambre"]
  totalsByRoom.push(`${totalRevenus} €`)
  rooms.forEach((room) => {
    const roomTotal = room.months.reduce((sum, item) => sum + item.bookedDays, 0)
    totalsByRoom.push(`${roomTotal} j`)
  })
  lines.push(toCsvLine(totalsByRoom))

  lines.push(toCsvLine(["TotalReservationsGlobal", "", `${totalJoursReserves} j`]))

  lines.push("")
  lines.push(toCsvLine([`### ExtrasSelectionnesEtDetailMensuel (${year}) ###`]))
  const extrasHeaders: string[] = ["Mois", "NombreExtrasSelectionnes"]
  extrasDetailed.forEach((extra) => {
    extrasHeaders.push(extra.extraName)
  })
  lines.push(toCsvLine(extrasHeaders))

  const extrasSelectedByMonth = new Map<number, number>()
  extrasSelectedItems.forEach((item) => {
    extrasSelectedByMonth.set(item.month, item.nbrSelected)
    totalExtrasSelectionnes += item.nbrSelected
  })

  let totalExtrasDetailed = 0
  for (let month = 1; month <= 12; month += 1) {
    const monthTotalSelected = extrasSelectedByMonth.get(month) ?? 0
    const row: Array<string | number> = [monthNumberToName(month), monthTotalSelected]

    extrasDetailed.forEach((extra) => {
      const selectedCount = extra.months.find((item) => item.month === month)?.selectedCount ?? 0
      row.push(selectedCount)
      totalExtrasDetailed += selectedCount
    })

    lines.push(toCsvLine(row))
  }

  const totalsByExtra: Array<string | number> = ["TotalParExtra", totalExtrasSelectionnes]
  extrasDetailed.forEach((extra) => {
    const extraTotal = extra.months.reduce((sum, item) => sum + item.selectedCount, 0)
    totalsByExtra.push(extraTotal)
  })
  lines.push(toCsvLine(totalsByExtra))

  lines.push("")
  lines.push(toCsvLine(["GenereLe", generatedAt]))
  return withBom(lines)
}
