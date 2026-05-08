import { describe, it, expect } from "vitest";
import { extractErrorMessage, extractSuccessMessage } from "@/infrastructure/utils/errorHandler";

describe("extractErrorMessage", () => {
  it("retourne 'Erreur inconnue' si erreur null", () => {
    expect(extractErrorMessage(null)).toBe("Erreur inconnue");
  });

  it("retourne le message du backend (objet avec message)", () => {
    const error = {
      response: {
        data: {
          message: "Erreur backend",
        },
      },
    };

    expect(extractErrorMessage(error)).toBe("Erreur backend");
  });

  it("retourne le texte brut si réponse string", () => {
    const error = {
      response: {
        data: "Erreur simple",
      },
    };

    expect(extractErrorMessage(error)).toBe("Erreur simple");
  });

  it("retourne le message axios si pas de data", () => {
    const error = {
      message: "Erreur Axios",
    };

    expect(extractErrorMessage(error)).toBe("Erreur Axios");
  });

  it("retourne 'Erreur inconnue' si aucun message disponible", () => {
    const error = {};

    expect(extractErrorMessage(error)).toBe("Erreur inconnue");
  });

  it("ignore data sans message et utilise message axios", () => {
    const error = {
      response: {
        data: {
          title: "Erreur",
        },
      },
      message: "Fallback Axios",
    };

    expect(extractErrorMessage(error)).toBe("Fallback Axios");
  });
});

describe("extractSuccessMessage", () => {
  it("retourne message par défaut si réponse null", () => {
    expect(extractSuccessMessage(null)).toBe("Opération réussie");
  });

  it("retourne une string brute", () => {
    expect(extractSuccessMessage("Succès OK")).toBe("Succès OK");
  });

  it("retourne message si objet avec message", () => {
    const response = {
      message: "Création réussie",
    };

    expect(extractSuccessMessage(response)).toBe("Création réussie");
  });

  it("retourne message par défaut si objet sans message", () => {
    const response = {
      status: 200,
    };

    expect(extractSuccessMessage(response)).toBe("Opération réussie");
  });
});