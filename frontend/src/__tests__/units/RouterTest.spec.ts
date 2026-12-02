import { describe, it, expect, beforeEach } from "vitest";
import router from "@/application/router";
import { RolesEnum } from "@/application/composables/roleEnum";

describe("Router Redirections", () => {
  beforeEach(async () => {
    localStorage.clear();
    await router.push("/");
  });

  it.each([
    "/profil",
    "/admin",
    "/admin/rooms",
    "/admin/extras",
    "/admin/users",
    "/analyses",
    "/analyses/revenues-monthly",
    "/analyses/room-booked-monhtly",
    "/analyses/extras-selected-monthly",
    "/analyses/extras-booked-monthly",
  ])("Redirige %s si pas autehentifié", async (route) => {
    await router.push(route);
    await router.isReady();

    expect(router.currentRoute.value.fullPath).toBe("/login");
  });

  it.each([
    { role: RolesEnum.Utilisateur, route: "/admin/rooms" },
    { role: RolesEnum.Utilisateur, route: "/admin/extras" },
    { role: RolesEnum.Utilisateur, route: "/admin/users" },
    { role: RolesEnum.Responsable, route: "/admin/users" },
    { role: RolesEnum.Utilisateur, route: "/analyses" },
  ])("Redirige $role si $route pas autorisé", async ({ role, route }) => {
    document.cookie = "token=fake";
    localStorage.setItem("role", role);

    await router.push(route);
    await router.isReady();

    expect(router.currentRoute.value.fullPath).toBe("/profil");
  });

});
