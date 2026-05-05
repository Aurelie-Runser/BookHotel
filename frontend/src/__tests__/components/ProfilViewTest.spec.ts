import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import { nextTick } from "vue";
import ProfilView from "@/application/views/user/ProfilView.vue";
import {
  GetProfil,
  UpdateUser,
  DeleteUser,
} from "@/domain/services/userService";

vi.mock("@/domain/services/userService", async () => ({
  GetProfil: vi.fn(),
  UpdateUser: vi.fn(),
  DeleteUser: vi.fn(),
}));

const pushMock = vi.fn();

vi.mock("vue-router", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    useRouter: () => ({
      push: pushMock,
    }),
  };
});

const logoutMock = vi.fn();

vi.mock("@/application/composables/useAuth.ts", async () => ({
  useAuth: () => ({
    logout: logoutMock,
  }),
}));

const mockedGetProfil = vi.mocked(GetProfil);
const mockedUpdateUser = vi.mocked(UpdateUser);
const mockedDeleteUser = vi.mocked(DeleteUser);

const mountProfil = () =>
  mount(ProfilView, {
    global: {
      stubs: {
        RouterLink: true,
        LoadIcon: true,
        UserForm: true,
        ToastComp: true,
      },
    },
  });

describe("ProfilView - User profile only", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.useFakeTimers();

    mockedGetProfil.mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    mockedUpdateUser.mockResolvedValue({});
    mockedDeleteUser.mockResolvedValue({});

    vi.spyOn(console, "error").mockImplementation(() => {});
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it("charge et affiche le profil dans UserForm", async () => {
    const wrapper = mountProfil();
    await flushPromises();

    expect(GetProfil).toHaveBeenCalled();
    expect(wrapper.vm.user.userFirstname).toBe("John");
    expect(wrapper.vm.user.userLastname).toBe("Doe");
    expect(wrapper.vm.user.userEmail).toBe("john@test.com");
  });

  it("affiche une erreur si GetProfil échoue et logout après timeout", async () => {
    mockedGetProfil.mockRejectedValueOnce(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();
    await nextTick();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");

    vi.runAllTimers();
    expect(logoutMock).toHaveBeenCalled();
  });

  it("met à jour le profil (UpdateUser)", async () => {
    const wrapper = mountProfil();
    await flushPromises();

    wrapper.vm.user.userLastname = "Smith";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(UpdateUser).toHaveBeenCalled();
    expect(wrapper.vm.toastType).toBe("success");
  });

  it("supprime le compte (DeleteUser)", async () => {
    window.confirm = vi.fn(() => true);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.deleteForm();

    expect(DeleteUser).toHaveBeenCalled();
    expect(logoutMock).toHaveBeenCalled();
  });

  it("affiche une erreur si UpdateUser échoue", async () => {
    mockedUpdateUser.mockRejectedValueOnce(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    wrapper.vm.user.userLastname = "Smith";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.showToast).toBe(true);
  });

  it("affiche 'Rien à modifier' si aucune modification", async () => {
    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.updateForm();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toContain("Rien à modifier");
  });

  it("affiche une erreur si DeleteUser échoue", async () => {
    mockedDeleteUser.mockRejectedValueOnce(new Error("fail"));

    window.confirm = vi.fn(() => true);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.deleteForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });
});