import { describe, it, expect, vi, beforeEach } from "vitest";
import { mount, flushPromises } from "@vue/test-utils";
import ExtraList from "@/application/views/extras/ExtraList.vue"; // adapte le path
import { extraService } from "@/domain/services/extraService";

// mocks
vi.mock("@/domain/services/extraService", () => ({
  extraService: {
    getAll: vi.fn(),
    create: vi.fn(),
    updateExtrasBatch: vi.fn(),
    bulkDelete: vi.fn(),
  },
}));

vi.mock("@/infrastructure/utils/errorHandler", () => ({
  extractErrorMessage: () => "Erreur API",
  extractSuccessMessage: () => "Succès API",
}));

const mountComp = () =>
  mount(ExtraList, {
    global: {
      stubs: {
        ToastComp: true,
      },
    },
  });

describe("ExtraList", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    vi.spyOn(console, "error").mockImplementation(() => {});
  });

  it("loadExtras succès", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Spa", extraDescription: "Relax", extraPrice: 10 },
    ]);

    const wrapper = mountComp();
    await flushPromises();

    expect(wrapper.vm.extras.length).toBe(1);
  });

  it("loadExtras erreur → toast", async () => {
    vi.mocked(extraService.getAll).mockRejectedValue(new Error("fail"));

    const wrapper = mountComp();
    await flushPromises();

    expect(wrapper.vm.showToast).toBe(true);
    expect(wrapper.vm.toastType).toBe("error");
  });

  it("addNewRow ajoute une ligne", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    await wrapper.vm.addNewRow();

    expect(wrapper.vm.extras[0].isNew).toBe(true);
  });

  it("empêche double création", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    await wrapper.vm.addNewRow();
    await wrapper.vm.addNewRow();

    expect(wrapper.vm.extras.length).toBe(1);
  });

  it("validation échoue → toast", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.addNewRow();

    await wrapper.vm.saveNewExtra();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("saveNewExtra succès", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);
    vi.mocked(extraService.create).mockResolvedValue({});

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.addNewRow();

    const newExtra = wrapper.vm.extras[0];
    newExtra.extraName = "Spa";
    newExtra.extraDescription = "Très relaxant";
    newExtra.extraPrice = 10;

    await wrapper.vm.saveNewExtra();
    await flushPromises();

    expect(extraService.create).toHaveBeenCalled();
    expect(wrapper.vm.toastType).toBe("success");
  });

  it("saveNewExtra erreur → toast", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);
    vi.mocked(extraService.create).mockRejectedValue(new Error());

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.addNewRow();

    const newExtra = wrapper.vm.extras[0];
    newExtra.extraName = "Spa";
    newExtra.extraDescription = "Très relaxant";
    newExtra.extraPrice = 10;

    await wrapper.vm.saveNewExtra();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("saveModifications sans modif → toast", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    await wrapper.vm.saveModifications();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("saveModifications validation fail", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "ok", extraDescription: "desc", extraPrice: 1 },
    ]);

    const wrapper = mountComp();
    await flushPromises();

    const extra = wrapper.vm.extras[0];
    extra.isEditing = true;
    extra.extraName = "a"; // invalide

    await wrapper.vm.saveModifications();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("saveModifications succès", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Spa", extraDescription: "desc ok", extraPrice: 1 },
    ]);

    vi.mocked(extraService.updateExtrasBatch).mockResolvedValue({});

    const wrapper = mountComp();
    await flushPromises();

    const extra = wrapper.vm.extras[0];
    extra.isEditing = true;

    await wrapper.vm.saveModifications();
    await flushPromises();

    expect(extraService.updateExtrasBatch).toHaveBeenCalled();
    expect(wrapper.vm.toastType).toBe("success");
  });

  it("deleteSelected cancel", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Spa", extraDescription: "desc", extraPrice: 1 },
    ]);

    window.confirm = vi.fn(() => false);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();

    expect(extraService.bulkDelete).not.toHaveBeenCalled();
  });

  it("deleteSelected succès", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Spa", extraDescription: "desc", extraPrice: 1 },
    ]);

    vi.mocked(extraService.bulkDelete).mockResolvedValue({});

    window.confirm = vi.fn(() => true);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();
    await flushPromises();

    expect(extraService.bulkDelete).toHaveBeenCalled();
    expect(wrapper.vm.toastType).toBe("success");
  });

  it("deleteSelected erreur → toast", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([
      { extraId: 1, extraName: "Spa", extraDescription: "desc", extraPrice: 1 },
    ]);

    vi.mocked(extraService.bulkDelete).mockRejectedValue(new Error());

    window.confirm = vi.fn(() => true);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.selectedIds.add(1);

    await wrapper.vm.deleteSelected();
    await flushPromises();

    expect(wrapper.vm.toastType).toBe("error");
  });

  it("toggleSelection ajoute/supprime", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.toggleSelection(1);
    expect(wrapper.vm.selectedIds.has(1)).toBe(true);

    wrapper.vm.toggleSelection(1);
    expect(wrapper.vm.selectedIds.has(1)).toBe(false);
  });

  it("sort change direction", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue([]);

    const wrapper = mountComp();
    await flushPromises();

    wrapper.vm.sort("extraName");
    expect(wrapper.vm.sortColumn).toBe("extraName");

    wrapper.vm.sort("extraName");
    expect(wrapper.vm.sortDirection).toBe("desc");
  });

  it("pagination fonctionne", async () => {
    vi.mocked(extraService.getAll).mockResolvedValue(
      Array.from({ length: 30 }, (_, i) => ({
        extraId: i + 1,
        extraName: "A" + i,
        extraDescription: "desc",
        extraPrice: 1,
      }))
    );

    const wrapper = mountComp();
    await flushPromises();

    expect(wrapper.vm.totalPages).toBeGreaterThan(1);

    wrapper.vm.currentPage = 2;

    expect(wrapper.vm.paginatedExtras.length).toBeGreaterThan(0);
  });
});