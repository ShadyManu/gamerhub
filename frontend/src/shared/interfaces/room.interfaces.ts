import { RoleEnum, WillParticipateEnum } from './backend.interfaces';

export interface RoomPreview {
  id: string;
  name: string;
  gameName: string;
  gameImageUrl: string;
  numberOfParticipants: number;
  numberOfActiveSessions: number;
}

export interface EditRoom {
  roomId: string;
  roomName: string;
  usersToAdd: string[];
  usersToRemove: string[];
}

export interface RemoveUsersFromRoom {
  roomId: string;
  userIds: string[];
}

export interface RespondRoomInvite {
  roomId: string;
  action: WillParticipateEnum;
}

export interface PendingInvite {
  roomId: string;
  gameImage: string;
  gameName: string;
  invitedBy: string;

  // frontend properties
  isRemoving?: boolean;
}

export interface RoomParticipant {
  id: string;
  username: string;
  profilePicture?: string;
  willParticipate: WillParticipateEnum;
  role: RoleEnum;
}
