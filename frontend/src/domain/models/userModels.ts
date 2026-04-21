export interface UserDto {
  userLastname: string;
  userFirstname: string;
  userEmail: string;
}

export interface UserCreateDto {
  userLastname: string;
  userFirstname: string;
  userEmail: string;
  userPassword: string;
}

export interface UserUpdateDto {
  userLastname: string;
  userFirstname: string;
  userEmail: string;
  userPassword?: string;
}

export interface UserLoginDto {
  email: string;
  password: string;
}
