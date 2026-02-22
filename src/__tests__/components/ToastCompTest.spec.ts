import { describe, expect, vi, beforeEach, test } from 'vitest'
import { mount, flushPromises } from '@vue/test-utils'
import ProfilView from '@/application/views/user/ProfilView.vue'
import * as userService from '@/domain/services/userService'
import * as authComposable from '@/application/composables/useAuth'
import { router } from '../setup'

describe('ProfilView - Tests controller (logique interne)', () => {

  beforeEach(() => {
    vi.restoreAllMocks()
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

    const wrapper = mount(ProfilView, {
      global: { plugins: [router] }
    })

    // immédiatement après mount → loading doit être true
    expect(wrapper.vm.loading).toBe(true)

    await flushPromises()

    expect(wrapper.vm.loading).toBe(false)
    expect(wrapper.vm.user.userLastname).toBe('Dupont')
  })

  test('affiche toast et appelle logout si erreur', async () => {
    vi.useFakeTimers()

    vi.spyOn(userService, 'GetProfil')
      .mockRejectedValue(new Error('Erreur API'))

    const logoutMock = vi.fn()

    vi.spyOn(authComposable, 'useAuth').mockReturnValue({
      logout: logoutMock
    } as any)

    const wrapper = mount(ProfilView, {
      global: { plugins: [router] }
    })

    await flushPromises()

    // Vérifie que le toast est activé
    expect(wrapper.vm.showToast).toBe(true)
    expect(wrapper.vm.toastType).toBe('error')

    expect(logoutMock).toHaveBeenCalled()
  })

})
