import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";
import { mount } from "@vue/test-utils";
import CustomDatePicker from "@/application/components/CustomDatePicker.vue";
import { nextTick } from "vue";

const mountComponent = (props = {}) =>
  mount(CustomDatePicker, {
    props: {
      modelValue: [null, null],
      ...props,
    },
  });

describe("CustomDatePicker", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.useFakeTimers();
    vi.setSystemTime(new Date("2026-01-01T00:00:00.000Z"));
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it("affiche un input vide par défaut", () => {
    const wrapper = mountComponent();
    const input = wrapper.find("input");

    expect(input.element.value).toBe("");
  });

  it("ouvre le picker au clic", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");

    expect(wrapper.vm.isOpen).toBe(true);
  });

  it("ferme le picker avec cancel", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const cancelBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === "Annuler");
    await cancelBtn?.trigger("click");

    expect(wrapper.vm.isOpen).toBe(false);
  });

  it("sélectionne une date de début", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const days = wrapper
      .findAll("button")
      .filter(
        (b) =>
          b.text().match(/^\d+$/) &&
          !b.attributes("disabled") &&
          !b.classes().includes("invisible"),
      );

    await days[10].trigger("click");

    expect(wrapper.vm.localValue[0]).not.toBeNull();
    expect(wrapper.vm.localValue[1]).toBeNull();
  });

  it("sélectionne une plage de dates", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const days = wrapper
      .findAll("button")
      .filter(
        (b) =>
          b.text().match(/^\d+$/) &&
          !b.attributes("disabled") &&
          !b.classes().includes("invisible"),
      );

    await days[10].trigger("click"); // start
    await days[15].trigger("click"); // end

    expect(wrapper.vm.localValue[0]).not.toBeNull();
    expect(wrapper.vm.localValue[1]).not.toBeNull();
  });

  it("réinitialise la sélection si on clique après une plage complète", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const days = wrapper
      .findAll("button")
      .filter(
        (b) =>
          b.text().match(/^\d+$/) &&
          !b.attributes("disabled") &&
          !b.classes().includes("invisible"),
      );

    await days[10].trigger("click"); // start
    await days[12].trigger("click"); // end

    await days[15].trigger("click"); // reset

    expect(wrapper.vm.localValue[0]).not.toBeNull();
    expect(wrapper.vm.localValue[1]).toBeNull();
  });

  it("émet update:modelValue lors de la validation", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const days = wrapper
      .findAll("button")
      .filter(
        (b) =>
          b.text().match(/^\d+$/) &&
          !b.attributes("disabled") &&
          !b.classes().includes("invisible"),
      );

    await days[10].trigger("click");
    await days[15].trigger("click");

    const validateBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === "Valider");
    await validateBtn?.trigger("click");

    expect(wrapper.emitted("update:modelValue")).toBeTruthy();
  });

  it("n'émet rien si on annule", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const cancelBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === "Annuler");
    await cancelBtn?.trigger("click");

    expect(wrapper.emitted("update:modelValue")).toBeFalsy();
  });

  it("efface la sélection avec le bouton Effacer", async () => {
    const wrapper = mountComponent({
      modelValue: [new Date(), new Date()],
    });

    await wrapper.find("input").trigger("click");
    await nextTick();

    const clearBtn = wrapper
      .findAll("button")
      .find((b) => b.text() === "Effacer");
    await clearBtn?.trigger("click");

    expect(wrapper.vm.localValue).toEqual([null, null]);
  });

  it("affiche correctement les dates sélectionnées dans l'input", async () => {
    const start = new Date(2024, 0, 10);
    const end = new Date(2024, 0, 15);

    const wrapper = mountComponent({
      modelValue: [start, end],
    });

    const input = wrapper.find("input");

    expect(input.element.value).toContain("10/01/2024");
    expect(input.element.value).toContain("15/01/2024");
  });

  it("empêche la sélection des dates avant minDate", async () => {
    const minDate = new Date();

    const wrapper = mountComponent({ minDate });

    await wrapper.find("input").trigger("click");
    await nextTick();

    const disabledDays = wrapper
      .findAll("button")
      .filter((b) => b.attributes("disabled") !== undefined);

    expect(disabledDays.length).toBeGreaterThan(0);
  });

  it("navigue vers le mois suivant", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const initialMonth = wrapper.vm.currentMonth;

    const nextBtn = wrapper.findAll("button")[1];
    await nextBtn.trigger("click");

    expect(wrapper.vm.currentMonth).not.toEqual(initialMonth);
  });

  it("change de mois avec nextMonth et prevMonth", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const initialMonth = new Date(wrapper.vm.currentMonth);

    const buttons = wrapper.findAll("button");
    const nextBtn = buttons[1];
    const prevBtn = buttons[0];

    await nextBtn.trigger("click");

    expect(wrapper.vm.currentMonth).not.toEqual(initialMonth);

    await prevBtn.trigger("click");

    expect(wrapper.vm.currentMonth.getMonth()).toBe(initialMonth.getMonth());
  });

  it("togglePicker fonctionne correctement", async () => {
    const wrapper = mountComponent();

    await wrapper.vm.togglePicker();
    expect(wrapper.vm.isOpen).toBe(true);

    await wrapper.vm.togglePicker();
    expect(wrapper.vm.isOpen).toBe(false);
  });

  it("remplace le start si on clique sur une date avant", async () => {
    const wrapper = mountComponent();

    await wrapper.find("input").trigger("click");
    await nextTick();

    const days = wrapper
      .findAll("button")
      .filter(
        (b) =>
          b.text().match(/^\d+$/) &&
          !b.attributes("disabled") &&
          !b.classes().includes("invisible"),
      );

    const first = days[10];
    const earlier = days[5];

    await first.trigger("click"); // start
    await nextTick();

    const firstDate = wrapper.vm.localValue[1];

    await earlier.trigger("click"); // clic AVANT → new start
    await nextTick();

    const newStart = wrapper.vm.localValue[0];

    expect(newStart).not.toEqual(firstDate);
    expect(wrapper.vm.localValue[1]).toBeNull();
  });
});
