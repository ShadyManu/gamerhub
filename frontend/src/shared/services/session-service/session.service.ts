import { inject, Injectable } from '@angular/core';
import {
  CreateSession,
  RespondSessionInvite,
  Session,
  SessionPreview,
  SessionPreviewResponse,
} from 'src/shared/interfaces/session.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';
import { ApiUtilsService } from '../api-utils/api-utils.service';

@Injectable({
  providedIn: 'root',
})
export class SessionService {
  private readonly api = inject(ApiUtilsService);
  private readonly SESSION_CONTROLLER = 'session';

  // GET
  public getSession(
    sessionId: string,
    abortSignal?: AbortSignal,
  ): Promise<Session | null> {
    return toPromise(
      this.api.query<Session>(`${this.SESSION_CONTROLLER}/${sessionId}`),
      abortSignal,
    );
  }
  public getSessions(
    roomId: string,
    abortSignal?: AbortSignal,
  ): Promise<SessionPreviewResponse[] | null> {
    return toPromise(
      this.api.query<SessionPreviewResponse[]>(
        `${this.SESSION_CONTROLLER}?roomId=${roomId}`,
      ),
      abortSignal,
    );
  }

  // POST
  public createSession(
    createSession: CreateSession,
    abortSignal?: AbortSignal,
  ): Promise<SessionPreview | null> {
    return toPromise(
      this.api.request<SessionPreview>(
        `${this.SESSION_CONTROLLER}`,
        createSession,
      ),
      abortSignal,
    );
  }

  // PATCH
  public respondInvite(
    respondSessionInvite: RespondSessionInvite,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.patch<boolean>(
        `${this.SESSION_CONTROLLER}/respond-invite`,
        respondSessionInvite,
      ),
      abortSignal,
    );
  }

  // DELETE
  public deleteSession(
    sessionId: string,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.delete<boolean>(`${this.SESSION_CONTROLLER}/${sessionId}`),
      abortSignal,
    );
  }
}
