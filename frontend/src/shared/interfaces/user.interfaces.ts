export interface User {
  username: string;
  email: string;
  emailVerified: boolean;
  firstName: string;
  lastName: string;
  appLanguage: LanguageEnum;
  profilePicture: string | null;
}

export enum LanguageEnum {
  IT_IT = 0,
  ES_ES = 1,
  EN_EN = 2,
}
