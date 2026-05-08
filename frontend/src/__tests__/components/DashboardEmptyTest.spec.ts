import { describe, it, expect, vi, beforeEach } from "vitest"
import { mount, flushPromises } from "@vue/test-utils"
import { router } from '../setup'

vi.mock("@/domain/services/analysesService", () => ({
  GetRevenuesMonthly: vi.fn(),
  GetRoomBookedMonthly: vi.fn(),
  GetExtrasSelectedMonthly: vi.fn(),
  GetExtrasBookedMonthly: vi.fn(),
}))

import * as analysesService from "@/domain/services/analysesService"

import RevenuesView from "@/application/views/analyses/RevenuesView.vue"
import RoomBookedMonhtlyView from "@/application/views/analyses/RoomBookedMonhtlyView.vue"
import ExtrasSelctedMonthlyView from "@/application/views/analyses/ExtrasSelctedMonthlyView.vue"
import ExtrasBookedMonthlyView from "@/application/views/analyses/ExtrasBookedMonthlyView.vue"

describe("AnalyseView - erreur récupération", () => {

  beforeEach(() => {
    vi.clearAllMocks()
  })

  it.each([
    ["RevenuesView", RevenuesView, "GetRevenuesMonthly"],
    ["RoomBookedMonhtlyView", RoomBookedMonhtlyView, "GetRoomBookedMonthly"],
    ["ExtrasSelctedMonthlyView", ExtrasSelctedMonthlyView, "GetExtrasSelectedMonthly"],
    ["ExtrasBookedMonthlyView", ExtrasBookedMonthlyView, "GetExtrasBookedMonthly"],
  ])(
    "affiche no-chart si %s échoue",
  async (_name, ViewComponent, serviceMethod) => {

    vi.spyOn(analysesService as any, serviceMethod)
      .mockRejectedValue(new Error("API Error"))

    const wrapper = mount(ViewComponent, {
      global: {
        stubs: {
          RouterLink: true,
          Line: true,
          LoadIcon: true,
          ToastComp: true,
        },
      },
    })

    await flushPromises()
    expect(wrapper.find(".no-chart").exists()).toBe(true)
    expect(wrapper.findComponent({ name: "Line" }).exists()).toBe(false)
    expect(wrapper.findComponent({ name: "Bar" }).exists()).toBe(false)
  })
})