import { LanguageEnum, User } from './user.interfaces';

export interface Register {
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface Login {
  identifier: string;
  password: string;
}

export interface LoginKeycloakResponse {
  accessToken: string;
  expiresIn: number;
  refreshExpiresIn: number;
  refreshToken: string;
  tokenType: string;
  notBeforePolicy: number;
  sessionState: string;
  scope: string;
}

interface UserDetails {
  id: string;
  email: string;
  emailVerified: boolean;
  username: string;
  firstName: string;
  lastName: string;
  created: string;
}

export interface LoginApiResponse {
  token: LoginKeycloakResponse;
  user: User;
}

export interface UpdateUser {
  newFirstName: string;
  newLastName: string;
  newUsername: string;
  oldPassword: string;
  newPassword: string;
  confirmPassword: string;
  language: LanguageEnum;
}

export interface DeleteUser {
  password: string;
}

export interface Logout {
  refreshToken: string;
}

export interface UploadProfilePicture {
  fileName: string;
  contentType: string;
  fileContent: number[];
}
