import type { RevenueMonthly } from "@/domain/models/Analyses/RevenuesMonthlyModels"
import type { RoomsBookedMonthly } from "@/domain/models/Analyses/RoomsBookedMonthlyModels"
import type { ExtrasSelectedMonthly } from "@/domain/models/Analyses/ExtrasSelectedMonthlyModels"

interface BuildAnalysesCsvParams {
  year: number
  revenues: RevenueMonthly
  roomsBooked: RoomsBookedMonthly
  extrasSelected: ExtrasSelectedMonthly
}

const SEPARATOR = ";"

const escapeCsvValue = (value: string | number): string => {
  const stringValue = String(value)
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
}: BuildAnalysesCsvParams): string => {
  const generatedAt = formatGeneratedAt(new Date())
  const lines: string[] = []
  let totalRevenus = 0
  let totalJoursReserves = 0
  let totalExtrasSelectionnes = 0

  lines.push(toCsvLine([`### RevenusMensuels (${year}) ###`]))
  lines.push(toCsvLine(["Mois", "MontantEUR"]))
  revenues.revenues.forEach((item) => {
    lines.push(toCsvLine([monthNumberToName(item.month), `${item.revenue} €`]))
    totalRevenus += item.revenue
  })
  lines.push(toCsvLine(["Total", `${totalRevenus} €`]))

  lines.push("")
  lines.push(toCsvLine([`### ChambresReserveesMensuelles (${year}) ###`]))
  const roomHeaders: string[] = ["Mois"]
  roomsBooked.roomsMonthly.forEach((room) => {
    roomHeaders.push(room.roomName)
  })
  lines.push(toCsvLine(roomHeaders))

  for (let month = 1; month <= 12; month += 1) {
    const row: Array<string | number> = [monthNumberToName(month)]

    roomsBooked.roomsMonthly.forEach((room) => {
      const bookedDays = room.months.find((item) => item.month === month)?.bookedDays ?? 0
      row.push(`${bookedDays} j`)
      totalJoursReserves += bookedDays
    })

    lines.push(toCsvLine(row))
  }

  const totalsByRoom: Array<string | number> = ["TotalParChambre"]
  roomsBooked.roomsMonthly.forEach((room) => {
    const roomTotal = room.months.reduce((sum, item) => sum + item.bookedDays, 0)
    totalsByRoom.push(`${roomTotal} j`)
  })
  lines.push(toCsvLine(totalsByRoom))

  lines.push(toCsvLine(["TotalGlobal", `${totalJoursReserves} j`]))

  lines.push("")
  lines.push(toCsvLine([`### ExtrasSelectionnesMensuels (${year}) ###`]))
  lines.push(toCsvLine(["Mois", "NombreExtrasSelectionnes"]))
  extrasSelected.extras.forEach((item) => {
    lines.push(toCsvLine([monthNumberToName(item.month), item.nbrSelected]))
    totalExtrasSelectionnes += item.nbrSelected
  })
  lines.push(toCsvLine(["Total", totalExtrasSelectionnes]))

  lines.push("")
  lines.push(toCsvLine(["GenereLe", generatedAt]))
  return withBom(lines)
}
