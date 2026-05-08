import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import { nextTick } from "vue";
import ProfilView from "@/application/views/user/ProfilView.vue";

import { GetProfil } from "@/domain/services/userService";
import { bookingService } from "@/domain/services/bookingService";
import { extraService } from "@/domain/services/extraService";

// mocks
vi.mock("@/domain/services/userService", () => ({
  GetProfil: vi.fn(),
  UpdateUser: vi.fn(),
  DeleteUser: vi.fn(),
}));

vi.mock("@/domain/services/bookingService", () => ({
  bookingService: {
    getByUser: vi.fn(),
    delete: vi.fn(),
    getById: vi.fn(),
    update: vi.fn(),
  },
}));

vi.mock("@/domain/services/extraService", () => ({
  extraService: {
    getAll: vi.fn(),
  },
}));

vi.mock("vue-router", async (importOriginal) => {
  const actual = (await importOriginal()) as any;
  return {
    ...actual,
    useRouter: () => ({ push: vi.fn() }),
  };
});

vi.mock("@/application/composables/useAuth.ts", () => ({
  useAuth: () => ({
    logout: vi.fn(),
  }),
}));

const mountProfil = () =>
  mount(ProfilView, {
    global: {
      stubs: {
        RouterLink: true,
        LoadIcon: true,
        ToastComp: true,
        UserForm: true,
      },
    },
  });

describe("ProfilView - bookings (coverage renforcée)", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.useFakeTimers();
  });

  it("affiche les bookings", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 0,
      },
    ]);

    const wrapper = mountProfil();
    await flushPromises();

    expect(wrapper.text()).toContain("Suite");
  });

  it("filtre les bookings", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite Deluxe",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 0,
      },
      {
        bookingId: 2,
        bookingRoomName: "Standard",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 0,
      },
    ]);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.find("#search-room").setValue("suite");

    expect(wrapper.text()).toContain("Suite Deluxe");
    expect(wrapper.text()).not.toContain("Standard");
  });

  it("supprime un booking (fix trigger click + canDelete mock)", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite",
        bookingStartDate: "2099-01-01", // futur => canDelete = true
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 0,
      },
    ]);

    vi.mocked(bookingService.delete).mockResolvedValue({});
    window.confirm = vi.fn(() => true);

    const wrapper = mountProfil();
    await flushPromises();

    const buttons = wrapper.findAll("button");

    const deleteBtn = buttons.find((b) => b.text().includes("Supprimer"));

    expect(deleteBtn).toBeTruthy();

    await deleteBtn!.trigger("click");
    await flushPromises();

    expect(bookingService.delete).toHaveBeenCalledTimes(1);
  });

  it("ouvre édition booking", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 1,
        bookingExtras: [{ extraId: 10 }],
      },
    ]);

    vi.mocked(bookingService.getById).mockResolvedValue({
      bookingRoomName: "Suite",
      bookingStartDate: "2099-01-01",
      bookingEndDate: "2099-01-02",
      bookingExtras: [{ extraId: 10 }],
    });

    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 10, extraName: "Spa", extraDescription: "Relax" },
    ]);

    const wrapper = mountProfil();
    await flushPromises();

    const editBtn = wrapper
      .findAll("button")
      .find((b) => b.text().includes("Modifier"));

    await editBtn!.trigger("click");
    await flushPromises();

    expect(bookingService.getById).toHaveBeenCalled();
    expect(extraService.getAll).toHaveBeenCalled();
  });

  it("saveEdit appelle update + refresh list", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 1,
        bookingExtras: [{ extraId: 10 }],
      },
    ]);

    vi.mocked(bookingService.getById).mockResolvedValue({
      bookingRoomName: "Suite",
      bookingStartDate: "2099-01-01",
      bookingEndDate: "2099-01-02",
      bookingExtras: [{ extraId: 10 }],
    });

    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 10, extraName: "Spa", extraDescription: "Relax" },
    ]);

    vi.mocked(bookingService.update).mockResolvedValue({});

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.startEdit(1);
    await flushPromises();

    await wrapper.vm.saveEdit();
    await flushPromises();

    expect(bookingService.update).toHaveBeenCalled();
    expect(bookingService.getByUser).toHaveBeenCalled();
  });

  it("cancelEdit reset état édition", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([]);

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.startEdit(1);
    wrapper.vm.cancelEdit();

    expect(wrapper.vm.editingBookingId).toBe(null);
  });

  it("affiche une erreur si deleteBooking échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([
      {
        bookingId: 1,
        bookingRoomName: "Suite",
        bookingStartDate: "2099-01-01",
        bookingEndDate: "2099-01-02",
        bookingExtrasNbr: 0,
      },
    ]);

    vi.mocked(bookingService.delete).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.deleteBooking(1);
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("affiche une erreur si startEdit échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([]);

    vi.mocked(bookingService.getById).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.startEdit(1);
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.editingBookingId).toBe(null);
  });

  it("ne fait rien si saveEdit sans id", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    const wrapper = mountProfil();
    await flushPromises();

    await wrapper.vm.saveEdit();

    expect(bookingService.update).not.toHaveBeenCalled();
  });

  it("affiche une erreur si saveEdit échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockResolvedValue([]);
    vi.mocked(bookingService.update).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    wrapper.vm.editingBookingId = 1;

    await wrapper.vm.saveEdit();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("fallback à [] si getByUser échoue", async () => {
    vi.mocked(GetProfil).mockResolvedValue({
      userLastname: "Doe",
      userFirstname: "John",
      userEmail: "john@test.com",
    });

    vi.mocked(bookingService.getByUser).mockRejectedValue(new Error("fail"));

    const wrapper = mountProfil();
    await flushPromises();

    expect(wrapper.vm.bookings).toEqual([]);
  });
});
