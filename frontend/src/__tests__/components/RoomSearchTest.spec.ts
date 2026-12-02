import { describe, test, expect, vi, beforeEach } from 'vitest'
import { mount, flushPromises } from '@vue/test-utils'
import { nextTick } from 'vue'
import RoomSearch from '@/application/views/rooms/RoomSearch.vue'

const mountRoomSearch = async () => {
  await router.push('/')
  await router.isReady()

  return mount(RoomSearch, {
    global: {
      plugins: [router],
      stubs: {
        RouterLink: true,
      },
    },
  })
}

// mock service
vi.mock('@/domain/services/roomService', () => ({
  roomService: {
    getAll: vi.fn()
  }
}))

import { roomService } from '@/domain/services/roomService'
import { router } from '../setup'

const mockRooms = [
  {
    roomId: 1,
    roomName: 'Chambre Luxe',
    roomPrice: 200,
    roomCapacity: 2,
    roomStar: 5,
    roomDescription: 'Top',
    roomIsOpen: true,
    roomPictureUrl: null
  },
  {
    roomId: 2,
    roomName: 'Chambre Eco',
    roomPrice: 50,
    roomCapacity: 1,
    roomStar: 2,
    roomDescription: 'Simple',
    roomIsOpen: true,
    roomPictureUrl: null
  },
  {
    roomId: 3,
    roomName: 'Chambre Fermée',
    roomPrice: 100,
    roomCapacity: 2,
    roomStar: 3,
    roomDescription: 'Hidden',
    roomIsOpen: false,
    roomPictureUrl: null
  }
]

describe('RoomSearch', () => {

  beforeEach(async () => {
    vi.clearAllMocks()
    vi.spyOn(console, 'error').mockImplementation(() => {})
  })

  test('affiche les chambres après chargement', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()

    await flushPromises()

    const cards = wrapper.findAll('[data-testid="room-card"]')

    // roomIsOpen false doit être filtrée
    expect(cards.length).toBe(2)

    expect(wrapper.text()).toContain('Chambre Luxe')
    expect(wrapper.text()).toContain('Chambre Eco')
    expect(wrapper.text()).not.toContain('Chambre Fermée')
  })

  test('filtre par nom', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()
    await flushPromises()

    const input = wrapper.find('input[placeholder="Nom de la chambre..."]')

    await input.setValue('luxe')
    await nextTick()

    expect(wrapper.text()).toContain('Chambre Luxe')
    expect(wrapper.text()).not.toContain('Chambre Eco')
  })

  test('filtre par prix minimum', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()
    await flushPromises()

    const inputs = wrapper.findAll('input[type="number"]')

    // minPrice
    await inputs[0].setValue(100)
    await nextTick()

    expect(wrapper.text()).toContain('Chambre Luxe')
    expect(wrapper.text()).not.toContain('Chambre Eco')
  })

  test('filtre par étoiles', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()
    await flushPromises()

    const star5Radio = wrapper.find(
      'input[type="radio"][name="stars"][value="5"]'
    )

    await star5Radio.setValue(true)

    await nextTick()

    expect(wrapper.text()).toContain('Chambre Luxe')
  })

  test('affiche message si aucune chambre', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()
    await flushPromises()

    // filtre impossible
    const input = wrapper.find('input[placeholder="Nom de la chambre..."]')
    await input.setValue('inexistant')
    await nextTick()

    expect(wrapper.text()).toContain('Aucune chambre')
    expect(wrapper.text()).toContain('Modifiez vos critères')
  })

  test('reset des filtres', async () => {
    vi.spyOn(roomService, 'getAll').mockResolvedValue(mockRooms)

    const wrapper = await mountRoomSearch()
    await flushPromises()

    const input = wrapper.find('input[placeholder="Nom de la chambre..."]')
    await input.setValue('luxe')
    await nextTick()

    expect(wrapper.text()).not.toContain('Chambre Eco')

    // bouton reset
    const resetBtn = wrapper
        .findAll('button')
        .find(btn => btn.text().includes('Réinitialiser'))

    await resetBtn!.trigger('click')
    await nextTick()

    expect(wrapper.text()).toContain('Chambre Luxe')
    expect(wrapper.text()).toContain('Chambre Eco')
  })

  test("affiche un toast si erreur backend et n'affiche ni grille ni chambres", async () => {
    vi.spyOn(roomService, 'getAll').mockRejectedValue(new Error('API down'))

    const wrapper = await mountRoomSearch()
    await flushPromises()
    await nextTick()

    // Toast affiché
    expect(wrapper.vm.showToast).toBe(true)
    expect(wrapper.vm.toastType).toBe('error')

    // Aucune chambre affichée
    const cards = wrapper.findAll('[data-testid="room-card"]')
    expect(cards.length).toBe(0)

    // Pas de texte "Réinitialiser les filtres"
    expect(wrapper.text()).not.toContain('Réinitialiser les filtres')
  })

})