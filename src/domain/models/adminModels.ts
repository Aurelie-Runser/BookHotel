import type { UserAdminDto } from "./userModels";

export interface Role {
  roleId: number;
  roleName: string ;
}

export interface AdminDto {
  users: UserAdminDto[];
  roles: Role[];
}
