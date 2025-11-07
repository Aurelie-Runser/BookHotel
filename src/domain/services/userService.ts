import apiClient from '@/infrastructure/utils/apiClient'
import type { UserDto, UserCreateDto, UserLoginDto, UserUpdateDto } from '@/domain/models/userModels'

export async function GetProfil(): Promise<UserDto> {
  try {
    const response = await apiClient.get('/user/profil/')

    return response.data
  } catch (error) {
    console.error(
      "Erreur lors de l'identification de l'utilisateur conneté :",
      error,
    )
    throw (
      "Erreur lors de l'identification de l'utilisateur conneté"
    )
  }
}

export async function AddUser(user: UserCreateDto) : Promise<boolean>{
  try {
    const response = await apiClient.post('/user', user)

    const token = response.data.token
    localStorage.setItem('token', JSON.stringify(token).replace(/"/g, ''))
    window.dispatchEvent(new Event('storage'));

    return true
  } catch (error) {
    console.error('Erreur lors de la connexion :', error)
    throw (
      'Erreur lors de l\'inscription'
    )
  }
}

export async function GetUserLogin(user: UserLoginDto): Promise<boolean> {
  try {
    const response = await apiClient.post('/user/login', user)

    const token = response.data.token
    localStorage.setItem('token', JSON.stringify(token).replace(/"/g, ''))
    window.dispatchEvent(new Event('storage'));
    
    return true
  } catch (error) {
    console.error('Erreur lors de la connexion :', error)
    throw (
      'Erreur lors de la connexion'
    )
  }
}

export async function UpdateUser(user: UserUpdateDto) {
  try {
    const response = await apiClient.put('/user', user)
    return response.data.message
  } catch (error) {
    console.error('Erreur lors de la modification de votre compte :', error)
    throw (
      'Erreur lors de la modififcation de votre compte'
    )
  }
}

export async function DeleteUser() {
  try {
    const response = await apiClient.delete('/user')
    return response.data.message
  } catch (error) {
    console.error('Erreur lors de la suppression de votre compte :', error)
    throw (
      'Erreur lors de la suppression de votre compte'
    )
  }
}