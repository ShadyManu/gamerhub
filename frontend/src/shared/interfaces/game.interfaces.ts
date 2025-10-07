export interface GamePreview {
  id: string;
  appId: number;
  name: string;
  smallDescription: string;
  imageUrl: string;

  // frontend only
  hasBeenPushedToLoadMoreResults: boolean;
}

export interface GameDetails {
  id: string;
  appId: number;
  name: string;
  smallDescription: string;
  description: string;
  imageUrl: string;
  officialWebsite: string | null;
  developers: string;
  publishers: string;
  releaseDate: string | null;
  isComingSoon: boolean | null;
  activePlayers: number | null;
  totalReviews: number | null;
  averageReviews: number | null;
}

export interface CreateRoom {
  gameId: string;
  name: string;
  invitedUsernames: string[];
}
