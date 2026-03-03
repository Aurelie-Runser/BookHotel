export interface Extra {
  extraId: number;
  extraName: string;
  extraDescription: string;
  extraPrice?: number;
}

export interface CreateExtraDto {
  extraName: string;
  extraDescription: string;
}

export interface UpdateExtraDto {
  extraName: string;
  extraDescription: string;
}

export interface ExtraBatchUpdateDto {
  extraId: number;
  extraName: string;
  extraDescription: string;
}

export interface ExtraFormData {
  extraId?: number;
  extraName: string;
  extraDescription: string;
  isEditing: boolean;
  isNew: boolean;
  errors?: {
    extraName?: string;
    extraDescription?: string;
  };
}

