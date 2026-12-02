import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import BookingView from "@/application/views/bookings/BookingView.vue";
import { vi } from "vitest";

vi.mock("vue-router", () => ({
  useRoute: () => ({
    params: {
      id: 1,
    },
  }),
  useRouter: () => ({
    push: vi.fn(),
  }),
}));

vi.mock("@/domain/services/roomService", () => ({
  roomService: {
    getById: vi.fn(),
  },
}));

vi.mock("@/domain/services/extraService", () => ({
  extraService: {
    getAll: vi.fn(),
  },
}));

vi.mock("@/domain/services/bookingService", () => ({
  bookingService: {
    createBooking: vi.fn(),
  },
}));

import { roomService } from "@/domain/services/roomService";
import { extraService } from "@/domain/services/extraService";
import { bookingService } from "@/domain/services/bookingService";

const mountComponent = () =>
  mount(BookingView, {
    global: {
      stubs: {
        CustomDatePicker: {
          template: "<div />",
          props: ["modelValue"],
        },
      },
    },
  });

describe("BookingView", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.spyOn(console, "error").mockImplementation(() => {});
  });

  // ---------------------------
  // LOAD ROOM
  // ---------------------------
  it("charge la chambre au montage", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({
      roomName: "Suite",
      roomDescription: "Top",
      roomPrice: 100,
    });

    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    expect(roomService.getById).toHaveBeenCalledWith(1);
    expect(wrapper.vm.room.roomName).toBe("Suite");
  });

  it("gère erreur loadRoom", async () => {
    vi.mocked(roomService.getById).mockRejectedValue(new Error("fail"));
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.errorMessage).not.toBe("");
  });

  // ---------------------------
  // LOAD EXTRAS
  // ---------------------------
  it("charge les extras", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Petit dej", extraPrice: 10 },
    ]);

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.extras.length).toBe(1);
  });

  it("gère erreur extras", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockRejectedValue(new Error());

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.error).toBe(
      "Erreur lors du chargement des extras."
    );
  });

  // ---------------------------
  // PRICE OVERVIEW
  // ---------------------------
  it("calcule correctement le prix", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({
      roomPrice: 100,
    });

    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraPrice: 10 },
    ]);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2026-05-01";
    wrapper.vm.bookingData.bookingEndDate = "2026-05-03";
    wrapper.vm.bookingData.extrasId = [1];

    const result = wrapper.vm.priceOverview;

    expect(result.nights).toBe(2);
    expect(result.extraPrice).toBe(10);
    expect(result.totalPrice).toBe(210);
  });

  // ---------------------------
  // VALIDATION
  // ---------------------------
  it("refuse si dates manquantes", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    await wrapper.vm.submitBooking();

    expect(wrapper.vm.error).toBe(
      "Veuillez sélectionner les dates."
    );
  });

  it("refuse si date fin < début", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2026-05-10";
    wrapper.vm.bookingData.bookingEndDate = "2026-05-05";

    await wrapper.vm.submitBooking();

    expect(wrapper.vm.error).toContain("strictement antérieure");
  });

  // ---------------------------
  // SUBMIT SUCCESS
  // ---------------------------
  it("envoie la réservation et redirige", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    vi.mocked(bookingService.createBooking).mockResolvedValue({
      checkoutUrl: "http://stripe.com",
    });

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2099-05-10";
    wrapper.vm.bookingData.bookingEndDate = "2099-05-12";

    delete window.location;
    window.location = { href: "" } as any;

    await wrapper.vm.submitBooking();

    expect(bookingService.createBooking).toHaveBeenCalled();
    expect(window.location.href).toBe("http://stripe.com");
  });

  // ---------------------------
  // API ERRORS
  // ---------------------------
  it("gère erreur 429", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    vi.mocked(bookingService.createBooking).mockRejectedValue({
      response: { status: 429 },
    });

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2099-05-10";
    wrapper.vm.bookingData.bookingEndDate = "2099-05-12";

    await wrapper.vm.submitBooking();

    expect(wrapper.vm.error).toContain("Trop de tentatives");
  });

  it("gère erreur 400", async () => {
    vi.mocked(bookingService.createBooking).mockRejectedValue({
      response: {
        status: 400,
        data: { message: "Bad data" },
      },
    });

    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2099-05-10";
    wrapper.vm.bookingData.bookingEndDate = "2099-05-12";

    await wrapper.vm.submitBooking();

    expect(wrapper.vm.error).toBe("Bad data");
  });

  it("gère erreur générique", async () => {
    vi.mocked(bookingService.createBooking).mockRejectedValue({
      response: {},
    });

    vi.mocked(roomService.getById).mockResolvedValue({});
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.bookingData.bookingStartDate = "2099-05-10";
    wrapper.vm.bookingData.bookingEndDate = "2099-05-12";

    await wrapper.vm.submitBooking();

    expect(wrapper.vm.error).toContain("Une erreur");
  });
});