import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import { nextTick } from "vue";
import ProfilView from "@/application/views/user/ProfilView.vue";
import {
  GetProfil,
  UpdateUser,
  DeleteUser,
} from "@/domain/services/userService";

// Mock services
vi.mock("@/domain/services/userService", () => ({
  GetProfil: vi.fn(),
  UpdateUser: vi.fn(),
  DeleteUser: vi.fn(),
}));

// Mock router
const pushMock = vi.fn();

vi.mock("vue-router", async (importOriginal) => {
  const actual = (await importOriginal()) as any;

  return {
    ...actual,
    useRouter: () => ({
      push: pushMock,
    }),
  };
});

// Mock auth
const logoutMock = vi.fn();

vi.mock("@/application/composables/useAuth.ts", () => ({
  useAuth: () => ({
    logout: logoutMock,
  }),
}));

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
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it("charge et affiche le profil dans UserForm", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    const wrapper = mountProfil();
    await flushPromises();

    expect(GetProfil).toHaveBeenCalled();
    expect(wrapper.vm.user.userFirstname).toBe("John");
    expect(wrapper.vm.user.userLastname).toBe("Doe");
    expect(wrapper.vm.user.userEmail).toBe("john@test.com");
  });

  it("affiche une erreur si GetProfil échoue et logout après timeout", async () => {
    vi.mocked(GetProfil).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();
    await nextTick();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");

    vi.runAllTimers();
    expect(logoutMock).toHaveBeenCalled();
  });

  it("met à jour le profil (UpdateUser)", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(UpdateUser).mockResolvedValue({});

    const wrapper = mountProfil();
    await flushPromises();

    // modification du modèle
    wrapper.vm.user.userLastname = "Smith";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(UpdateUser).toHaveBeenCalled();
    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("success");
  });

  it("supprime le compte (DeleteUser)", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(DeleteUser).mockResolvedValue({});

    window.confirm = vi.fn(() => true);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.deleteForm();

    expect(DeleteUser).toHaveBeenCalled();
    expect(logoutMock).toHaveBeenCalled();
  });

  it("affiche une erreur si UpdateUser échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(UpdateUser).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    wrapper.vm.user.userLastname = "Smith";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.showToast).toBe(true);
  });

  it("affiche 'Rien à modifier' si aucune modification", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.updateForm();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toContain("Rien à modifier");
  });

  it("affiche une erreur si DeleteUser échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(DeleteUser).mockRejectedValue(new Error("fail"));

    window.confirm = vi.fn(() => true);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.deleteForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });
});
