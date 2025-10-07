import {
  LoginApiResponse,
  UpdateUser,
} from './../../../shared/interfaces/auth.interfaces';
import {
  patchState,
  signalStore,
  withComputed,
  withMethods,
  withProps,
  withState,
} from '@ngrx/signals';
import { computed, inject, InjectionToken } from '@angular/core';
import { LanguageEnum } from 'src/shared/interfaces/user.interfaces';

type UserState = {
  errorMessage: string | null;

  token: string | null;
  refreshToken: string | null;
  expiresIn: number | null;

  username: string | null;
  email: string | null;
  emailVerified: boolean | null;
  firstName: string | null;
  lastName: string | null;
  profilePicture: string | null;

  languageSelected: LanguageEnum;
};

const initialState: UserState = {
  errorMessage: null,

  token: null,
  refreshToken: null,
  expiresIn: null,

  username: null,
  email: null,
  emailVerified: null,
  firstName: null,
  lastName: null,
  profilePicture: null,

  languageSelected: LanguageEnum.EN_EN,
};

const USER_STATE = new InjectionToken<UserState>('UserState', {
  factory: () => initialState,
});

export const UserStore = signalStore(
  { providedIn: 'root' },
  withState(() => inject(USER_STATE)),
  withProps(() => ({})),
  withProps((store) => ({})),
  withProps((store) => ({})),
  withComputed((store) => ({
    language: computed(() => {
      switch (store.languageSelected()) {
        case LanguageEnum.ES_ES:
          return 'es-ES';
        case LanguageEnum.IT_IT:
          return 'it-IT';
        case LanguageEnum.EN_EN:
          return 'en-EN';
        default:
          return 'en-EN';
      }
    }),
  })),
  withMethods((store) => ({
    setErrorMessage(errorMessage: string | null): void {
      patchState(store, { errorMessage });
    },
    setRefreshToken(
      token: string,
      refreshToken: string,
      expiresIn: number,
    ): void {
      patchState(store, { token, refreshToken, expiresIn });
    },
    setLanguage(language: LanguageEnum): void {
      patchState(store, { languageSelected: language });
    },
    setUserDetailsAndToken(loginResponse: LoginApiResponse): void {
      patchState(store, {
        token: loginResponse.token.accessToken,
        refreshToken: loginResponse.token.refreshToken,
        expiresIn: loginResponse.token.expiresIn,

        username: loginResponse.user.username,
        email: loginResponse.user.email,
        emailVerified: loginResponse.user.emailVerified,
        firstName: loginResponse.user.firstName,
        lastName: loginResponse.user.lastName,
        languageSelected: loginResponse.user.appLanguage,
        profilePicture: loginResponse.user.profilePicture,
      });
    },
    updateUser(updateUser: UpdateUser): void {
      patchState(store, {
        firstName: updateUser.newFirstName,
        lastName: updateUser.newLastName,
        username: updateUser.newUsername,
        languageSelected: updateUser.language,
      });
    },
    updateProfilePicture(profilePicture: string | null) {
      patchState(store, { profilePicture });
    },
    logout(): void {
      patchState(store, initialState);
    },
  })),
);
