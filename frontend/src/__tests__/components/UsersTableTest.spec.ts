import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import UsersTable from "@/application/components/UsersTable.vue";
import { nextTick } from "vue";

// 🔥 Mock service PROPRE
vi.mock("@/domain/services/adminService", () => ({
  GetUsersAdmin: vi.fn(),
  UpdateUsersAdmin: vi.fn(),
}));

import {
  GetUsersAdmin,
  UpdateUsersAdmin,
} from "@/domain/services/adminService";

// Factory
const mountComponent = () =>
  mount(UsersTable, {
    global: {
      stubs: {
        LoadIcon: true,
        ToastComp: true,
      },
    },
  });

// Mock data
const mockUsers = [
  {
    userId: 1,
    userFirstname: "John",
    userLastname: "Doe",
    userRoleName: "USER",
  },
  {
    userId: 2,
    userFirstname: "Jane",
    userLastname: "Smith",
    userRoleName: "ADMIN",
  },
];

const mockRoles = ["USER", "ADMIN"];

describe("UsersAdmin", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  // -------------------------
  // LOAD
  // -------------------------
  it("charge les utilisateurs et rôles au mount", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    const wrapper = mountComponent();
    await flushPromises();

    expect(GetUsersAdmin).toHaveBeenCalled();
    expect(wrapper.vm.users.length).toBe(2);
    expect(wrapper.vm.roles).toEqual(mockRoles);
  });

  it("affiche une erreur si le chargement échoue", async () => {
    vi.mocked(GetUsersAdmin).mockRejectedValue(new Error("fail"));

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");
  });

  // -------------------------
  // CHANGE DETECTION
  // -------------------------
  it("detecte un changement de rôle (isChange)", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.isChange).toBe(false);

    // modification
    wrapper.vm.users[0].userRoleName = "ADMIN";

    await nextTick();

    expect(wrapper.vm.isChange).toBe(true);
  });

  it("detecte une ligne modifiée (isRowChanged)", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.users[1].userRoleName = "USER";

    expect(wrapper.vm.isRowChanged(wrapper.vm.users[1], 1)).toBe(true);
  });

  // -------------------------
  // UPDATE
  // -------------------------
  it("n'appelle pas l'API si aucun changement", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    const wrapper = mountComponent();
    await flushPromises();

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(UpdateUsersAdmin).not.toHaveBeenCalled();
    expect(wrapper.vm.toastType).toBe("error");
  });

  it("envoie uniquement les utilisateurs modifiés", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: [
        {
          userId: 1,
          userFirstname: "John",
          userLastname: "Doe",
          userRoleName: "USER",
        },
      ],
      roles: ["USER", "ADMIN"],
    });

    vi.mocked(UpdateUsersAdmin).mockResolvedValue({});

    const wrapper = mountComponent();
    await flushPromises();

    // ⚠️ IMPORTANT → modifier une valeur différente
    wrapper.vm.users[0].userRoleName = "ADMIN";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(UpdateUsersAdmin).toHaveBeenCalledWith([
      {
        userId: 1,
        userRoleName: "ADMIN",
      },
    ]);
  });

  it("affiche un succès après update", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: [
        {
          userId: 1,
          userFirstname: "John",
          userLastname: "Doe",
          userRoleName: "USER",
        },
      ],
      roles: ["USER", "ADMIN"],
    });

    vi.mocked(UpdateUsersAdmin).mockResolvedValue({});

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.users[0].userRoleName = "ADMIN";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("success");
    expect(wrapper.vm.showToast).toBe(true);
  });

  it("met à jour originalUsers après succès", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    vi.mocked(UpdateUsersAdmin).mockResolvedValue({});

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.users[0].userRoleName = "ADMIN";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(wrapper.vm.originalUsers[0].userRoleName).toBe("ADMIN");
  });

  it("affiche une erreur si update échoue", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    vi.mocked(UpdateUsersAdmin).mockRejectedValue(new Error("fail"));

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.users[0].userRoleName = "ADMIN";

    await wrapper.vm.updateForm();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });

  // -------------------------
  // UI
  // -------------------------
  it("désactive le bouton si aucun changement", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: mockUsers,
      roles: mockRoles,
    });

    const wrapper = mountComponent();
    await flushPromises();

    const button = wrapper.find("button");

    expect(button.attributes("disabled")).toBeDefined();
  });

  it("active le bouton si changement", async () => {
    vi.mocked(GetUsersAdmin).mockResolvedValue({
      users: [
        {
          userId: 1,
          userFirstname: "John",
          userLastname: "Doe",
          userRoleName: "USER",
        },
      ],
      roles: ["USER", "ADMIN"],
    });

    const wrapper = mountComponent();
    await flushPromises();

    const button = wrapper.find("button");

    // au début → disabled
    expect(button.attributes("disabled")).toBeDefined();

    // on modifie
    wrapper.vm.users[0].userRoleName = "ADMIN";
    await nextTick();

    // maintenant → enabled
    expect(button.attributes("disabled")).toBeUndefined();
  });
});
