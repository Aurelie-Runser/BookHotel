import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import RoomList from "@/application/views/rooms/RoomList.vue";
import { roomService } from "@/domain/services/roomService";


const pushMock = vi.fn();

vi.mock("vue-router", () => ({
  useRouter: () => ({
    push: pushMock,
  }),
}));

vi.mock("@/domain/services/roomService", () => ({
  roomService: {
    getAll: vi.fn(),
    bulkDelete: vi.fn(),
  },
}));

const roomsMock = [
  {
    roomId: 1,
    roomName: "Suite Deluxe",
    roomDescription: "Vue mer",
    roomPrice: 100,
    roomCapacity: 2,
    roomStar: 4,
    roomIsOpen: true,
  },
  {
    roomId: 2,
    roomName: "Chambre simple",
    roomDescription: "Budget",
    roomPrice: 50,
    roomCapacity: 1,
    roomStar: 2,
    roomIsOpen: false,
  },
];


const mountComponent = () =>
  mount(RoomList, {
    global: {
      stubs: {
        Transition: false,
      },
    },
  });

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(roomService.getAll).mockResolvedValue(roomsMock);
  vi.spyOn(console, "error").mockImplementation(() => {});
});


describe("RoomList", () => {

    it("charge les chambres au montage", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    expect(roomService.getAll).toHaveBeenCalledWith(true);
    expect(wrapper.vm.rooms.length).toBe(2);
  });

  it("gère erreur API", async () => {
    vi.mocked(roomService.getAll).mockRejectedValue(new Error("fail"));

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.vm.rooms).toEqual([]);
    expect(wrapper.vm.showToast).toBe(true);
  });

  it("filtre les chambres", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.searchQuery = "suite";

    expect(wrapper.vm.filteredRooms.length).toBe(1);
    expect(wrapper.vm.filteredRooms[0].roomName).toBe("Suite Deluxe");
  });

  it("redirige vers création", async () => {
    const wrapper = mountComponent();

    wrapper.vm.goToNew();

    expect(pushMock).toHaveBeenCalledWith("/admin/rooms/new");
  });

  it("redirige vers édition", async () => {
    const wrapper = mountComponent();

    wrapper.vm.goToEdit(1);

    expect(pushMock).toHaveBeenCalledWith("/admin/rooms/1");
  });

  it("toggle sélection", async () => {
    const wrapper = mountComponent();

    wrapper.vm.toggleSelection(1);
    expect(wrapper.vm.selectedIds.has(1)).toBe(true);

    wrapper.vm.toggleSelection(1);
    expect(wrapper.vm.selectedIds.has(1)).toBe(false);
  });

  it("select all", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.allSelected = true;

    expect(wrapper.vm.selectedIds.size).toBe(2);
  });

  it("deselect all", async () => {
    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.allSelected = true;
    wrapper.vm.allSelected = false;

    expect(wrapper.vm.selectedIds.size).toBe(0);
  });

  it("supprime les chambres sélectionnées", async () => {
    vi.mocked(roomService.bulkDelete).mockResolvedValue(undefined);

    const confirmSpy = vi.spyOn(window, "confirm").mockReturnValue(true);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();

    expect(roomService.bulkDelete).toHaveBeenCalledWith([1]);
    expect(wrapper.vm.rooms.length).toBe(1);
    expect(wrapper.vm.selectedIds.size).toBe(0);
  });

  it("annule suppression si confirm false", async () => {
    vi.spyOn(window, "confirm").mockReturnValue(false);

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();

    expect(roomService.bulkDelete).not.toHaveBeenCalled();
  });

  it("gère erreur suppression", async () => {
    vi.spyOn(window, "confirm").mockReturnValue(true);

    vi.mocked(roomService.bulkDelete).mockRejectedValue(new Error("fail"));

    const wrapper = mountComponent();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");
  });

  it("génère étoiles", () => {
    const wrapper = mountComponent();

    expect(wrapper.vm.getStars(3)).toBe("⭐⭐⭐");
  });

  it("affiche toast success", async () => {
    const wrapper = mountComponent();

    wrapper.vm.showToastMessage("OK", "success");

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastMessage).toBe("OK");
  });

  it("affiche état vide si aucune chambre", async () => {
    vi.mocked(roomService.getAll).mockResolvedValue([]);

    const wrapper = mountComponent();
    await flushPromises();

    expect(wrapper.text()).toContain("Aucune chambre");
  });
});
