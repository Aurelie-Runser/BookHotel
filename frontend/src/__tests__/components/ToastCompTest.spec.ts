import { describe, expect, vi, beforeEach, test } from 'vitest'
import { mount, flushPromises } from '@vue/test-utils'
import ProfilView from '@/application/views/user/ProfilView.vue'
import { bookingService } from '@/domain/services/bookingService'
import * as userService from '@/domain/services/userService'
import { router } from '../setup'

const logoutMock = vi.fn()

vi.mock('@/application/composables/useAuth', () => ({
  useAuth: () => ({
    logout: logoutMock
  })
}))

import * as authComposable from '@/application/composables/useAuth'

describe('ProfilView - Tests controller (logique interne)', () => {

  beforeEach(() => {
    vi.restoreAllMocks()
    vi.spyOn(console, 'error').mockImplementation(() => {})
  })

  test('appelle GetProfil au mount', async () => {
    const spy = vi.spyOn(userService, 'GetProfil')
      .mockResolvedValue({
        userLastname: 'Dupont',
        userFirstname: 'Jean',
        userEmail: 'jean@test.com'
      })

    mount(ProfilView, {
      global: { plugins: [router] }
    })

    await flushPromises()

    expect(spy).toHaveBeenCalledTimes(1)
  })

  test('met loading à true puis false après succès', async () => {
    vi.spyOn(userService, 'GetProfil')
      .mockResolvedValue({
        userLastname: 'Dupont',
        userFirstname: 'Jean',
        userEmail: 'jean@test.com'
      })

    vi.spyOn(bookingService, 'getByUser')
      .mockResolvedValue([])

    const wrapper = mount(ProfilView, {
      global: { plugins: [router] }
    })

    // immédiatement après mount → loading doit être true
    expect(wrapper.vm.loading).toBe(true)

    await flushPromises()

    expect(wrapper.vm.user.userLastname).toBe('Dupont')
    expect(wrapper.vm.loading).toBe(false)
  })

  test('affiche toast et appelle logout si erreur', async () => {
    vi.useFakeTimers()

    vi.spyOn(userService, 'GetProfil')
      .mockRejectedValue(new Error('Erreur API'))

    const wrapper = mount(ProfilView, {
      global: { plugins: [router] }
    })

    await flushPromises()

    // ✅ Toast affiché
    expect(wrapper.vm.showToast).toBe(true)
    expect(wrapper.vm.toastType).toBe('error')

    // 🔥 Avance le temps de 5 secondes
    vi.advanceTimersByTime(5000)

    expect(logoutMock).toHaveBeenCalled()

    vi.useRealTimers()
  })

})
