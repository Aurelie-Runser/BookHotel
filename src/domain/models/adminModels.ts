
export interface UserAdminDto {
  userId: number;
  userRoleId: number;
}

export interface UserAdminDtoExtand {
  userId: number;
  userLastname: string;
  userFirstname: string;
  userRoleId: number;
}

export interface Role {
  roleId: number;
  roleName: string ;
}

export interface AdminDto {
  users: UserAdminDtoExtand[];
  roles: Role[];
}
