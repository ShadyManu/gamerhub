export interface Message {
  username: string;
  messageText: string;
  pictureUrl: string | null;
  timestamp: string;

  // frontend computed properties
  isMe: boolean;
  profilePicture: string | null;
  isRead: boolean;
}

export interface SessionUser {
  username: string;
  profilePicture: string | null;
}

export interface MessageCollection {
  id: string;
  sessionId: string;
  users: SessionUser[];
  messages: Message[];
}

export interface UploadPicture {
  file: FormData;
  sessionId: string;
}

export interface UploadSessionPictureResult {
  sessionFileResourceId: string;
  imageUrl: string;
}

export interface GetUsers {
  sessionId: string;
  usernames: string[];
}
