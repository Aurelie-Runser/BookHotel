export interface Room {
  roomId: number;
  roomName: string;
  roomDescription: string;
  roomPictureUrl?: string | null;
  roomPicture?: string | null;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen?: boolean;
}

export interface CreateRoomDto {
  roomName: string;
  roomDescription: string;
  roomPicture?: string | null;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen: boolean;
}

export interface UpdateRoomDto {
  roomName: string;
  roomDescription: string;
  roomPicture?: string | null;
  roomPrice: number;
  roomCapacity: number;
  roomStar: number;
  roomIsOpen: boolean;
}

// 29/01 INUTILE
// export interface RoomFormData {
//   roomId?: number;
//   roomName: string;
//   roomDescription: string;
//   roomPrice: number;
//   roomCapacity: number;
//   roomStar: number;
//   roomIsOpen: boolean;
//   isEditing: boolean;
//   isNew: boolean;
//   errors?: {
//     roomName?: string;
//     roomDescription?: string;
//     roomPrice?: string;
//     roomCapacity?: string;
//     roomStar?: string;
//   };
// }

export type RoomForm = {
  roomName: string
  roomDescription: string
  roomPicture?: string | null
  roomPrice: number
  roomCapacity: number
  roomStar: number
  roomIsOpen: boolean
}