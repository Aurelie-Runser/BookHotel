import { describe, it, expect, vi, beforeEach } from "vitest"

// Mock FileReader
class MockFileReader {
  result: string | ArrayBuffer | null = null
  onload: (() => void) | null = null

  readAsDataURL(file: File) {
    this.result = "data:image/jpeg;base64,TEST_BASE64"
    this.onload?.()
  }
}

import { usePictureUpload } from "@/application/composables/usePictureUpload"

describe("usePictureUpload", () => {

  beforeEach(() => {
    vi.restoreAllMocks()

    // Mock FileReader
    vi.stubGlobal("FileReader", MockFileReader as any)

    // Mock URL API
    vi.stubGlobal("URL", {
      createObjectURL: vi.fn(() => "blob:test-url"),
      revokeObjectURL: vi.fn()
    })
  })

  it("accepte une image valide", () => {
    const { handlePictureChange, pictureFile, pictureSrc, pictureByte, errorPicture } = usePictureUpload()

    const file = new File(["test"], "image.jpg", { type: "image/jpeg" })

    const event = {
      target: { files: [file] }
    } as unknown as Event

    handlePictureChange(event)

    expect(errorPicture.value).toBe("")
    expect(pictureFile.value).toBe(file)
    expect(pictureSrc.value).toContain("blob:")
    expect(pictureByte.value).toBe("TEST_BASE64")
  })

  it("rejette un mauvais type MIME", () => {
    const { handlePictureChange, errorPicture } = usePictureUpload()

    const file = new File(["test"], "file.txt", { type: "text/plain" })

    const event = {
      target: { files: [file] }
    } as unknown as Event

    handlePictureChange(event)

    expect(errorPicture.value).toContain("Format de fichier non autorisé")
  })

  it("rejette une extension invalide", () => {
    const { handlePictureChange, errorPicture } = usePictureUpload()

    const file = new File(["test"], "image.bmp", { type: "image/jpeg" })

    const event = {
      target: { files: [file] }
    } as unknown as Event

    handlePictureChange(event)

    expect(errorPicture.value).toContain("Extension de fichier non autorisée")
  })

  it("rejette un fichier trop volumineux", () => {
    const { handlePictureChange, errorPicture } = usePictureUpload()

    const bigFile = new File(
      [new Uint8Array(3 * 1024 * 1024)], // 3 Mo
      "big.jpg",
      { type: "image/jpeg" }
    )

    const event = {
      target: { files: [bigFile] }
    } as unknown as Event

    handlePictureChange(event)

    expect(errorPicture.value).toContain("trop volumineuse")
  })

  it("reset correctement les valeurs", () => {
    const { setExistingPicture, removePicture, pictureSrc, pictureByte } = usePictureUpload()

    setExistingPicture("BASE64_TEST")

    expect(pictureSrc.value).toContain("data:image")

    removePicture()

    expect(pictureSrc.value).toBeUndefined()
    expect(pictureByte.value).toBeNull()
  })

  it("charge une image existante", () => {
    const { setExistingPicture, pictureSrc, pictureByte } = usePictureUpload()

    setExistingPicture("BASE64_TEST")

    expect(pictureByte.value).toBe("BASE64_TEST")
    expect(pictureSrc.value).toContain("base64")
  })

  it("révoque l'ancienne URL lors d'un nouvel upload", () => {
    const { handlePictureChange } = usePictureUpload()

    const file1 = new File(["a"], "a.jpg", { type: "image/jpeg" })
    const file2 = new File(["b"], "b.jpg", { type: "image/jpeg" })

    const event1 = { target: { files: [file1] } } as unknown as Event
    const event2 = { target: { files: [file2] } } as unknown as Event

    handlePictureChange(event1)
    handlePictureChange(event2)

    expect(URL.revokeObjectURL).toHaveBeenCalled()
  })

  it("ne fait rien si aucun fichier", () => {
    const { handlePictureChange, pictureFile } = usePictureUpload()

    const event = {
      target: { files: [] }
    } as unknown as Event

    handlePictureChange(event)

    expect(pictureFile.value).toBeUndefined()
  })

})