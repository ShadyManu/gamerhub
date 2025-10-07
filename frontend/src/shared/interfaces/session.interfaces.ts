import { RoleEnum, WillParticipateEnum } from './backend.interfaces';
import { Poll } from './poll.interfaces';

export interface CreateSession {
  roomId: string;
  name: string;
  startDate: string;
  endDate: string;
}

export interface SessionPreview {
  id: string;
  roomId: string;
  name: string;
  startDate: string;
  endDate: string;
  participantCount: number;
  willParticipate: WillParticipateEnum;
  role: RoleEnum;

  // frontend only
  machineStartDateTime: number;
}

export interface SessionPreviewResponse {
  day: string;
  sessions: SessionPreview[];
}

export interface SessionParticipant {
  id: string;
  sessionId: string;
  userId: string;
  willParticipate: WillParticipateEnum;
  role: RoleEnum;
  username: string;
  profilePicture: string | null;
}

export interface SessionFileResource {
  id: string;
  sessionId: string;
  name: string;
  type: string;
  url: string;
}

export interface Session {
  id: string;
  roomId: string;
  name: string;

  startDate: string | null;
  endDate: string | null;

  chatId: string;

  participants: SessionParticipant[];
  fileResources: SessionFileResource[];
  polls: Poll[];
}

export interface RespondSessionInvite {
  sessionId: string;
  action: WillParticipateEnum;
}
