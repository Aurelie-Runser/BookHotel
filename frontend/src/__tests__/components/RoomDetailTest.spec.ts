import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import { nextTick, ref } from "vue";
import RoomDetail from "@/application/views/rooms/RoomDetail.vue";

const mockRouterPush = vi.fn();
const mockRoute = {
  params: { id: "new" },
};

vi.mock("vue-router", () => ({
  useRouter: () => ({
    push: mockRouterPush,
  }),
  useRoute: () => mockRoute,
}));

const mockGetById = vi.hoisted(() => vi.fn());
const mockCreate = vi.hoisted(() => vi.fn());
const mockUpdate = vi.hoisted(() => vi.fn());
const mockDelete = vi.hoisted(() => vi.fn());

vi.mock("@/domain/services/roomService", () => ({
  roomService: {
    getById: mockGetById,
    create: mockCreate,
    update: mockUpdate,
    delete: mockDelete,
  },
}));

const mockHandlePictureChange = vi.fn();
const mockRemovePicture = vi.fn();

vi.mock("@/application/composables/usePictureUpload", () => ({
  usePictureUpload: () => ({
    pictureFile: ref(null),
    pictureSrc: ref(null),
    pictureByte: ref("fake-base64"),
    errorPicture: ref(""),
    handlePictureChange: mockHandlePictureChange,
    removePicture: mockRemovePicture,
  }),
}));

vi.mock("@/infrastructure/utils/errorHandler", () => ({
  extractErrorMessage: (e: any) => e?.message || "error",
  extractSuccessMessage: () => "success",
}));

const factory = (routeOverride = {}) => {
  mockRoute.params = { id: "new", ...routeOverride };

  return mount(RoomDetail, {
    global: {
      stubs: {
        Transition: false,
      },
    },
  });
};

describe("RoomDetail.vue", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.spyOn(console, "error").mockImplementation(() => {});
  });

  it("affiche correctement le mode création", async () => {
    const wrapper = factory();

    expect(wrapper.text()).toContain("Nouvelle chambre");
  });

  it("charge une chambre en mode édition", async () => {
    mockRoute.params.id = "1";

    mockGetById.mockResolvedValue({
      roomName: "Chambre test",
      roomDescription: "Desc",
      roomPictureUrl: null,
      roomPrice: 100,
      roomCapacity: 2,
      roomStar: 4,
      roomIsOpen: true,
    });

    const wrapper = factory({ id: "1" });

    await flushPromises();

    expect(mockGetById).toHaveBeenCalledWith(1, true);
    expect(wrapper.vm.form.roomName).toBe("Chambre test");
  });

  it("valide correctement le formulaire invalide", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "ab";
    wrapper.vm.form.roomDescription = "123";
    wrapper.vm.form.roomPrice = 0;

    const valid = wrapper.vm.validate();

    expect(valid).toBe(false);
    expect(wrapper.vm.errors.roomName).not.toBe("");
    expect(wrapper.vm.errors.roomPrice).toBe("Prix invalide");
  });

  it("valide correctement le formulaire valide", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "Chambre OK";
    wrapper.vm.form.roomDescription = "Bonne description";
    wrapper.vm.form.roomPrice = 100;
    wrapper.vm.form.roomCapacity = 2;
    wrapper.vm.form.roomStar = 4;
    wrapper.vm.pictureByte = "img";

    const valid = wrapper.vm.validate();

    expect(valid).toBe(true);
  });

  it("crée une chambre avec succès", async () => {
    vi.useFakeTimers();

    mockCreate.mockResolvedValue({});

    const wrapper = factory();

    wrapper.vm.form.roomName = "Chambre OK";
    wrapper.vm.form.roomDescription = "Bonne description";
    wrapper.vm.form.roomPrice = 100;
    wrapper.vm.form.roomCapacity = 2;
    wrapper.vm.form.roomStar = 3;

    await wrapper.vm.save();

    expect(mockCreate).toHaveBeenCalled();

    vi.runAllTimers();

    expect(mockRouterPush).toHaveBeenCalledWith("/admin/rooms");
  });

  it("met à jour une chambre avec succès", async () => {
    mockRoute.params.id = "2";
    mockUpdate.mockResolvedValue({ message: "updated" });

    const wrapper = factory({ id: "2" });

    wrapper.vm.form.roomName = "Update Room";
    wrapper.vm.form.roomDescription = "Valid desc";
    wrapper.vm.form.roomPrice = 120;
    wrapper.vm.form.roomCapacity = 2;
    wrapper.vm.form.roomStar = 3;

    await wrapper.vm.save();

    expect(mockUpdate).toHaveBeenCalledWith(2, expect.any(Object));
  });

  it("empêche la sauvegarde si le formulaire est invalide", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "a";

    await wrapper.vm.save();

    expect(mockCreate).not.toHaveBeenCalled();
  });

  it("supprime une chambre après confirmation", async () => {
    vi.useFakeTimers();

    mockRoute.params.id = "5";
    mockDelete.mockResolvedValue({});

    global.confirm = vi.fn(() => true);

    const wrapper = factory({ id: "5" });

    await wrapper.vm.deleteRoom();

    expect(mockDelete).toHaveBeenCalledWith(5);

    vi.runAllTimers();

    expect(mockRouterPush).toHaveBeenCalledWith("/admin/rooms");
  });

  it("n'effectue pas la suppression si annulée", async () => {
    mockRoute.params.id = "5";
    global.confirm = vi.fn(() => false);

    const wrapper = factory({ id: "5" });

    await wrapper.vm.deleteRoom();

    expect(mockDelete).not.toHaveBeenCalled();
  });

  it("navigue correctement avec retour", async () => {
    const wrapper = factory();

    await wrapper.vm.goBack();

    expect(mockRouterPush).toHaveBeenCalledWith("/admin/rooms");
  });

  it("calcule correctement les étoiles", async () => {
    const wrapper = factory();

    expect(wrapper.vm.getStars(3)).toBe("⭐⭐⭐☆☆");
  });

  it("affiche un toast d'erreur si le chargement échoue", async () => {
    mockRoute.params.id = "1";

    mockGetById.mockRejectedValue(new Error("LOAD ERROR"));

    const consoleSpy = vi.spyOn(console, "error").mockImplementation(() => {});

    const wrapper = factory({ id: "1" });

    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toBe("LOAD ERROR");
    expect(wrapper.vm.showToast).toBe(true);

    expect(consoleSpy).toHaveBeenCalled();

    consoleSpy.mockRestore();
  });

  it("affiche une erreur pour une capacité invalide", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "Chambre OK";
    wrapper.vm.form.roomDescription = "Bonne description";
    wrapper.vm.form.roomPrice = 100;

    wrapper.vm.form.roomCapacity = 0;
    wrapper.vm.form.roomStar = 5;

    const valid = wrapper.vm.validate();

    expect(valid).toBe(false);
    expect(wrapper.vm.errors.roomCapacity).toBe("Entre 1 et 20");
  });

  it("affiche une erreur pour un nombre d'étoiles invalide", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "Chambre OK";
    wrapper.vm.form.roomDescription = "Bonne description";
    wrapper.vm.form.roomPrice = 100;

    wrapper.vm.form.roomCapacity = 1;
    wrapper.vm.form.roomStar = 6;

    const valid = wrapper.vm.validate();

    expect(valid).toBe(false);
    expect(wrapper.vm.errors.roomStar).toBe("Entre 1 et 5");
  });

  it("affiche un toast d'erreur si le formulaire est invalide lors de la sauvegarde", async () => {
    const wrapper = factory();

    wrapper.vm.form.roomName = "a";

    await wrapper.vm.save();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toBe("Vérifiez les champs");
  });

  it("affiche un toast d'erreur si la création échoue", async () => {
    vi.useFakeTimers();

    mockCreate.mockRejectedValue(new Error("API ERROR"));

    const wrapper = factory();

    wrapper.vm.form.roomName = "Chambre OK";
    wrapper.vm.form.roomDescription = "Bonne description";
    wrapper.vm.form.roomPrice = 100;
    wrapper.vm.form.roomCapacity = 2;
    wrapper.vm.form.roomStar = 3;

    await wrapper.vm.save();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toBe("API ERROR");
  });

  it("affiche un toast d'erreur si la suppression échoue", async () => {
    mockRoute.params.id = "5";

    global.confirm = vi.fn(() => true);
    mockDelete.mockRejectedValue(new Error("DELETE ERROR"));

    const wrapper = factory({ id: "5" });

    await wrapper.vm.deleteRoom();

    expect(wrapper.vm.toastType).toBe("error");
    expect(wrapper.vm.toastMessage).toBe("DELETE ERROR");
  });
});