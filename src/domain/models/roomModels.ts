export interface Room {
  roomId: number;
  roomName: string;
  roomDescription: string;
  roomPicture?: null | string;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen?: boolean;
}

export interface CreateRoomDto {
  roomName: string;
  roomDescription: string;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen: boolean;
}

export interface UpdateRoomDto {
  roomName: string;
  roomDescription: string;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen: boolean;
}

export interface RoomFormData {
  roomId?: number;
  roomName: string;
  roomDescription: string;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen: boolean;
  isEditing: boolean;
  isNew: boolean;
  errors?: {
    roomName?: string;
    roomDescription?: string;
    roomPrice?: string;
    roomCapacity?: string;
    roomStar?: string;
  };
}

