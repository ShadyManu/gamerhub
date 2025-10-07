import { inject, Injectable } from '@angular/core';
import { ApiUtilsService } from '../api-utils/api-utils.service';
import {
  AnswerPoll,
  CreatePoll,
  Poll,
} from 'src/shared/interfaces/poll.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';

@Injectable({
  providedIn: 'root',
})
export class PollService {
  private readonly api = inject(ApiUtilsService);
  private readonly POLL_CONTROLLER = 'poll';

  // POST
  public createPoll(
    createPoll: CreatePoll,
    abortSignal?: AbortSignal,
  ): Promise<Poll | null> {
    return toPromise(
      this.api.request<Poll>(`${this.POLL_CONTROLLER}`, createPoll),
      abortSignal,
    );
  }

  // PATCH
  public answerPoll(
    answerPoll: AnswerPoll,
    abortSignal?: AbortSignal,
  ): Promise<Poll | null> {
    return toPromise(
      this.api.patch<Poll>(`${this.POLL_CONTROLLER}`, answerPoll),
      abortSignal,
    );
  }
}
