import type { AxiosError } from 'axios';

interface ApiErrorResponse {
  title?: string;
  status?: number;
  message?: string;
  details?: string;
}

export const extractErrorMessage = (error: any): string => {
  if (!error) return 'Erreur inconnue';

  const axiosError = error as AxiosError<ApiErrorResponse>;
  
  if (axiosError.response?.data) {
    const data = axiosError.response.data;
    
    // Format du middleware backend: { title, status, message, details }
    if (typeof data === 'object' && data.message) {
      return data.message;
    }
    
    // Réponse texte simple
    if (typeof data === 'string') {
      return data;
    }
  }

  // Message d'erreur Axios par défaut
  if (axiosError.message) {
    return axiosError.message;
  }

  return 'Erreur inconnue';
};

export const extractSuccessMessage = (response: any): string => {
  if (!response) return 'Opération réussie';
  
  // Réponse texte simple du backend (ex: "Add Room. Id : 14")
  if (typeof response === 'string') {
    return response;
  }
  
  // Objet avec message
  if (typeof response === 'object' && response.message) {
    return response.message;
  }
  
  return 'Opération réussie';
};

