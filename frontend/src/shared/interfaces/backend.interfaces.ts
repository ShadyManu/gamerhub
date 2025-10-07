export interface Result<T> {
  data: T | null;
  error?: ResultError;
}

export interface ResultError {
  message: string;
  innerException: string | null;
}

export enum WillParticipateEnum {
  Pending = 0,
  Yes = 1,
  No = 2,
}

export enum RoleEnum {
  Host = 0,
  Participant = 1,
}
