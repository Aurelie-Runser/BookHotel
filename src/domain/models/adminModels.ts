
export interface UserAdminDto {
  userId: number;
  userRoleName: string;
}

export interface UserAdminDtoExtand {
  userId: number;
  userLastname: string;
  userFirstname: string;
  userRoleName: string;
}

export interface AdminDto {
  users: UserAdminDtoExtand[];
  roles: string[];
}
