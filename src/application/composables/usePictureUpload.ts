import { ref } from 'vue'

export function usePictureUpload() {
  const pictureFile = ref<File | undefined>()
  const pictureSrc = ref<string | undefined>()
  const pictureByte = ref<string | null>()
  const errorPicture = ref<string>('')

  // Indique si pictureSrc est un objectURL (true) ou Base64 (false)
  const isObjectURL = ref(false)

  const allowedMimeTypes = ['image/jpeg', 'image/png', 'image/webp']
  const allowedExtensions = ['jpg', 'jpeg', 'png', 'webp']

  const handlePictureChange = (event: Event) => {
    const input = event.target as HTMLInputElement
    const file = input.files?.[0]
    errorPicture.value = ''

    if (!file) return

    // Vérification MIME
    if (!allowedMimeTypes.includes(file.type)) {
      errorPicture.value = 'Format de fichier non autorisé (jpg, jpeg, png, webp uniquement).'
      resetInput()
      return
    }

    // Vérification extension
    const extension = file.name.split('.').pop()?.toLowerCase()
    if (!extension || !allowedExtensions.includes(extension)) {
      errorPicture.value = 'Extension de fichier non autorisée.'
      resetInput()
      return
    }

    // Vérification taille
    const maxSize = 2 * 1024 * 1024 // 2 Mo
    if (file.size > maxSize) {
      errorPicture.value = 'La photo est trop volumineuse (2 Mo maximum).'
      resetInput()
      return
    }

    // Prévisualisation
    pictureFile.value = file
    if (pictureSrc.value && isObjectURL.value) {
      URL.revokeObjectURL(pictureSrc.value)
    }
    pictureSrc.value = URL.createObjectURL(file)
    isObjectURL.value = true

    // Conversion en Base64
    const reader = new FileReader()
    reader.onload = () => {
      if (typeof reader.result === 'string') {
        pictureByte.value = reader.result.split(',')[1] ?? null
      } else {
        errorPicture.value = 'Erreur lors de la lecture du fichier.'
      }
    }
    reader.readAsDataURL(file)
  }

  const resetInput = () => {
    pictureFile.value = undefined
    pictureByte.value = null

    if (pictureSrc.value) {
      if (isObjectURL.value) {
        URL.revokeObjectURL(pictureSrc.value)
      }
      pictureSrc.value = undefined
      isObjectURL.value = false
    }
  }

  const removePicture = () => {
    resetInput()
    errorPicture.value = ''
  }

  const setExistingPicture = (base64: string, mimeType = 'image/jpeg') => {
    resetInput()
    pictureByte.value = base64
    pictureSrc.value = `data:${mimeType};base64,${base64}`
    isObjectURL.value = false
  }

  return {
    pictureFile,
    pictureSrc,
    pictureByte,
    errorPicture,
    handlePictureChange,
    removePicture,
    setExistingPicture,
  }
}
