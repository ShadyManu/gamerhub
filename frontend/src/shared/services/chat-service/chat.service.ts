import { inject, Injectable } from '@angular/core';
import { ApiUtilsService } from '../api-utils/api-utils.service';
import {
  GetUsers,
  MessageCollection,
  SessionUser,
} from 'src/shared/interfaces/chat.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';
import { SessionFileResource } from 'src/shared/interfaces/session.interfaces';

@Injectable({
  providedIn: 'root',
})
export class ChatService {
  private readonly api = inject(ApiUtilsService);

  private readonly CHAT_CONTROLLER = 'chat';

  // GET
  public getSessionMessages(
    sessionId: string,
    abortSignal?: AbortSignal,
  ): Promise<MessageCollection | null> {
    return toPromise(
      this.api.query<MessageCollection | null>(
        `${this.CHAT_CONTROLLER}/${sessionId}`,
      ),
      abortSignal,
    );
  }

  // POST
  public uploadChatPicture(
    uploadPicture: FormData,
    abortSignal?: AbortSignal,
  ): Promise<SessionFileResource | null> {
    return toPromise(
      this.api.request<SessionFileResource | null>(
        `${this.CHAT_CONTROLLER}/upload-picture`,
        uploadPicture,
      ),
      abortSignal,
    );
  }
  public getSessionUsers(
    sessionId: string,
    usernames: string[],
    abortSignal?: AbortSignal,
  ): Promise<SessionUser[] | null> {
    const body: GetUsers = {
      sessionId,
      usernames,
    };
    return toPromise(
      this.api.request<SessionUser[] | null>(
        `${this.CHAT_CONTROLLER}/users`,
        body,
      ),
      abortSignal,
    );
  }

  // DELETE
  public deleteChatPicture(
    sessionId: string,
    sessionFileResourceId: string,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.delete<boolean | null>(
        `${this.CHAT_CONTROLLER}/${sessionId}/${sessionFileResourceId}`,
      ),
      abortSignal,
    );
  }
}
