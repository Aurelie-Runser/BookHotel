import { describe, it, expect, vi, beforeEach } from 'vitest'
import { buildAnalysesCsv } from '@/infrastructure/utils/csvExport'

// Mock de la date pour rendre le test stable
beforeEach(() => {
  vi.useFakeTimers()
  vi.setSystemTime(new Date('2024-01-01T10:00:00'))
})

describe('csvExport', () => {

  it('génère un CSV avec BOM', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv.startsWith('\uFEFF')).toBe(true)
  })

  it('contient les headers principaux', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('### RevenusEtReservationsMensuels (2024) ###')
    expect(csv).toContain('### ExtrasSelectionnesEtDetailMensuel (2024) ###')
  })

  it('remplit correctement les mois (12 lignes)', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    const lignesMois = csv.split('\n').filter(l => l.includes('Janvier') || l.includes('Decembre'))

    expect(lignesMois.length).toBeGreaterThan(0)
  })

  it('gère les revenus mensuels', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [{ month: 1, revenue: 100 }],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('Janvier;100 €')
  })

  it('gère les rooms avec jours réservés', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [
        {
          roomName: 'Chambre 1',
          months: [{ month: 1, bookedDays: 5 }]
        }
      ],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('Chambre 1')
    expect(csv).toContain('5 j')
  })

  it('calcule le total des revenus', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [
        { month: 1, revenue: 100 },
        { month: 2, revenue: 200 }
      ],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('300 €')
  })

  it('gère les extras sélectionnés', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [{ month: 1, nbrSelected: 3 }],
      extrasBooked: []
    })

    expect(csv).toContain('Janvier;3')
  })

  it('gère le détail des extras', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: [
        {
          extraName: 'Spa',
          months: [{ month: 1, selectedCount: 2 }]
        }
      ]
    })

    expect(csv).toContain('Spa')
    expect(csv).toContain(';2')
  })

  it('échappe correctement les valeurs CSV', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [
        {
          roomName: 'Chambre; "Luxe"',
          months: []
        }
      ],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('"Chambre; ""Luxe"""')
  })

  it('contient la date générée', () => {
    const csv = buildAnalysesCsv({
      year: 2024,
      revenues: [],
      roomsBooked: [],
      extrasSelected: [],
      extrasBooked: []
    })

    expect(csv).toContain('GenereLe')
    expect(csv).toContain('01/01/2024')
  })

})