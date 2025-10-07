interface PollOption {
  id: string;
  pollId: string;
  option: string;
  rank: number;
  answers: PollAnswer[];

  // Frontend only
  percentage: number;
}

interface PollAnswer {
  id: string;
  pollOptionId: string;
  username: string;
  profilePicture: string | null;
}

export interface Poll {
  id: string;
  question: string;
  options: PollOption[];
  canUsersAddOptions: boolean;
  canUsersVoteMultipleOptions: boolean;
  endDate: string | null;
}

export interface CreatePoll {
  sessionId: string;
  question: string;
  canUsersVoteMultipleOptions: boolean;
  durationInHours: number;
  options: string[];
}

export interface AnswerPoll {
  pollId: string;
  pollOptionIds: string[];
}
