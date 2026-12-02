import { describe, test, expect, vi, beforeEach } from 'vitest'
import { mount, flushPromises } from '@vue/test-utils'
import LoginView from '@/application/views/user/LoginView.vue'
import { nextTick } from 'vue'

vi.mock('@/domain/services/userService', () => ({
  GetUserLogin: vi.fn()
}))

const pushMock = vi.fn()

vi.mock('vue-router', () => ({
  useRouter: () => ({
    push: pushMock
  })
}))

import { GetUserLogin } from '@/domain/services/userService'

describe('LoginView', () => {

  beforeEach(() => {
    vi.clearAllMocks()
  })

  test('redirige vers /profil après connexion réussie', async () => {
    vi.mocked(GetUserLogin).mockResolvedValue({})

    const wrapper = mount(LoginView, {
      global: {
        stubs: {
          RouterLink: true,
          ToastComp: true
        }
      }
    })

    await wrapper.find('#Email').setValue('test@test.com')
    await wrapper.find('#Password').setValue('123456')

    await wrapper.find('form').trigger('submit.prevent')

    await flushPromises()

    expect(GetUserLogin).toHaveBeenCalled()
    expect(pushMock).toHaveBeenCalledWith('/profil')
  })

  test("affiche un message d'erreur si login échoue", async () => {
    vi.mocked(GetUserLogin).mockRejectedValue(new Error('fail'))

    const wrapper = mount(LoginView, {
      global: {
        stubs: {
          RouterLink: true,
          ToastComp: true
        }
      }
    })

    await wrapper.find('#Email').setValue('test@test.com')
    await wrapper.find('#Password').setValue('wrong')

    await wrapper.find('form').trigger('submit.prevent')

    await flushPromises()
    await nextTick()

    expect(wrapper.vm.showToast).toBe(true)
    expect(wrapper.vm.toastType).toBe('error')
    expect(wrapper.vm.toastMessage)
      .toBe('Échec de la connexion. Vérifiez vos identifiants.')
  })

})