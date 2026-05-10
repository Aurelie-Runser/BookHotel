import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import RoomUserDetail from "@/application/views/rooms/RoomUserDetail.vue";
import { roomService } from "@/domain/services/roomService";

const pushMock = vi.fn();

vi.mock("vue-router", () => ({
  useRoute: () => ({
    params: { id: 1 },
  }),
  useRouter: () => ({
    push: pushMock,
  }),
}));

vi.mock("@/domain/services/roomService", () => ({
  roomService: {
    getById: vi.fn(),
  },
}));

const defaultRoom = {
  roomId: 1,
  roomName: "Suite Deluxe",
  roomDescription: "Vue mer",
  roomPrice: 120,
  roomCapacity: 2,
  roomStar: 4,
  roomIsOpen: true,
  roomPictureUrl: "",
};

const mountComponent = () =>
  mount(RoomUserDetail, {
    global: {
      stubs: {
        RouterLink: {
          template: '<a :href="to"><slot /></a>',
          props: ["to"],
        },
      },
    },
  });

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(roomService.getById).mockResolvedValue(defaultRoom as Room);
  vi.spyOn(console, "error").mockImplementation(() => {});
});

describe("RoomUserDetail", () => {
  it("charge la chambre au montage", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    expect(roomService.getById).toHaveBeenCalledWith(1);
    expect(wrapper.vm.room.roomName).toBe("Suite Deluxe");
  });

  it("affiche notFound si room inexistante", async () => {
    vi.mocked(roomService.getById).mockResolvedValue(null as any);

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.notFound).toBe(true);
  });

  it("gère erreur API et affiche notFound", async () => {
    vi.mocked(roomService.getById).mockRejectedValue(new Error("fail"));

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.notFound).toBe(true);
  });

  it("affiche le lien de réservation", async () => {
    vi.mocked(roomService.getById).mockResolvedValue({
      ...defaultRoom,
      roomId: 42,
    } as Room);

    const wrapper = mountComponent();
    await flushPromises();

    const bookingLink = wrapper.find('a[href="/bookings/42"]');

    expect(bookingLink.exists()).toBe(true);
    expect(bookingLink.text()).toContain("Réserver cette chambre");
  });

  it("affiche le lien retour", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    const links = wrapper.findAll('a[href="/rooms"]');

    expect(links.length).toBeGreaterThan(0);
  });

  it("affiche les étoiles de la chambre", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.text()).toContain("Chambre 4 étoiles");
  });
});
