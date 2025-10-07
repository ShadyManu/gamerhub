import {
  DeleteUser,
  Logout,
  UpdateUser,
} from './../../interfaces/auth.interfaces';
import { inject, Injectable } from '@angular/core';
import {
  Login,
  LoginApiResponse,
  LoginKeycloakResponse,
  Register,
} from 'src/shared/interfaces/auth.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';
import { UserStore } from 'src/app/tabs/user/user.store';
import { ApiUtilsService } from '../api-utils/api-utils.service';
import { fromEvent, interval, switchMap, takeUntil } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly apiUtil = inject(ApiUtilsService);
  private readonly userStore = inject(UserStore);

  private stopRefreshToken$ = new AbortController();

  private readonly AUTH_CONTROLLER = 'auth';

  public register(
    register: Register,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.apiUtil.request<boolean>(
        `${this.AUTH_CONTROLLER}/register`,
        register,
      ),
      abortSignal,
    );
  }

  public login(
    login: Login,
    abortSignal?: AbortSignal,
  ): Promise<LoginApiResponse | null> {
    this.stopRefreshToken$ = new AbortController();

    return toPromise(
      this.apiUtil.request<LoginApiResponse>(
        `${this.AUTH_CONTROLLER}/login`,
        login,
      ),
      abortSignal,
    );
  }

  public updateUser(
    updateUser: UpdateUser,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.apiUtil.patch<boolean>(`${this.AUTH_CONTROLLER}/update`, updateUser),
      abortSignal,
    );
  }
  public updateProfilePicture(
    uploadProfilePicture: FormData,
    abortSignal?: AbortSignal,
  ): Promise<string | null> {
    return toPromise(
      this.apiUtil.request<string>(
        `${this.AUTH_CONTROLLER}/upload-profile-picture`,
        uploadProfilePicture,
      ),
      abortSignal,
    );
  }

  public deleteUser(
    deleteUser: DeleteUser,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.apiUtil.request<boolean>(
        `${this.AUTH_CONTROLLER}/delete`,
        deleteUser,
      ),
      abortSignal,
    );
  }

  public startTokenRefresh() {
    const expiresInSeconds = this.userStore.expiresIn();
    if (!expiresInSeconds) return;

    interval((expiresInSeconds - 10) * 1000)
      .pipe(
        takeUntil(fromEvent(this.stopRefreshToken$.signal, 'abort')),
        switchMap(async () => {
          const response = await this.refresh();
          if (!response) return;

          this.userStore.setRefreshToken(
            response.accessToken,
            response.refreshToken,
            response.expiresIn,
          );
        }),
      )
      .subscribe();
  }

  public async refresh(
    abortSignal?: AbortSignal,
  ): Promise<LoginKeycloakResponse | null> {
    const refreshToken = this.userStore.refreshToken();
    if (!refreshToken) return null;

    return toPromise(
      this.apiUtil.request<LoginKeycloakResponse>(
        `${this.AUTH_CONTROLLER}/refresh`,
        { refreshToken },
      ),
      abortSignal,
    );
  }

  public async logout(abortSignal?: AbortSignal): Promise<void> {
    this.stopRefreshToken$.abort();

    const refreshToken = this.userStore.refreshToken();
    if (refreshToken) {
      const logout: Logout = { refreshToken };
      this.apiUtil.request(`${this.AUTH_CONTROLLER}/logout`, logout);
    }

    window.location.href = 'user/auth';
  }
}
