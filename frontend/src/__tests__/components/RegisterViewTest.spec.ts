import { describe, it, expect, vi, beforeEach } from "vitest"
import { mount, flushPromises } from "@vue/test-utils"
import { nextTick } from "vue"
import LoginView from "@/application/views/user/LoginView.vue"
import { GetUserLogin } from "@/domain/services/userService"

vi.mock("@/domain/services/userService", () => ({
  GetUserLogin: vi.fn(),
}))

const pushMock = vi.fn()

vi.mock('vue-router', () => ({
  useRouter: () => ({
    push: pushMock
  })
}))

const mountLogin = () => {
  return mount(LoginView, {
    global: {
      stubs: {
        RouterLink: true,
      },
    },
  })
}

describe("LoginView", () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it("redirige vers /profil si connexion réussie", async () => {
    vi.mocked(GetUserLogin).mockResolvedValue({} as any)

    const wrapper = mountLogin()
    await flushPromises()

    await wrapper.find('form').trigger('submit.prevent')
    await flushPromises()

    const router = (wrapper.vm as any).$router
    expect(pushMock).toHaveBeenCalledWith('/profil')
  })

  it("affiche un message d'erreur si la connexion échoue", async () => {
    vi.mocked(GetUserLogin).mockRejectedValue(new Error("fail"))

    const wrapper = mountLogin()
    await flushPromises()

    await wrapper.find('form').trigger('submit.prevent')
    await flushPromises()
    await nextTick()

    expect(wrapper.vm.showToast).toBe(true)
    expect(wrapper.vm.toastType).toBe("error")
    expect(wrapper.vm.toastMessage).toContain("Échec de la connexion")
  })
})