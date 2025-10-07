export interface SteamReview {
  profileSteamId: string;
  nickname: string;
  profilePicture: string;
  playTime: string;
  review: string;
  isPositive: boolean;
  hasBeenPushedToLoadNewReviews: boolean;
}

export interface SteamReviews {
  appId: number;
  totalReviews: number;
  averageReviews: number;
  cursor: string | null;
  reviews: SteamReview[];
}

export interface GetSteamReviews {
  appId: number;
  cursor: string | null;
}
