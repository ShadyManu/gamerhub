import { inject, Injectable } from '@angular/core';
import { ApiUtilsService } from '../api-utils/api-utils.service';
import { CreateFeedback } from 'src/shared/interfaces/feedback.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';

@Injectable({
  providedIn: 'root',
})
export class FeedbackService {
  private readonly api = inject(ApiUtilsService);
  private readonly FEEDBACK_CONTROLLER = 'feedback';

  // POST
  public createFeedback(
    createFeedback: CreateFeedback,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.request<boolean>(`${this.FEEDBACK_CONTROLLER}`, createFeedback),
      abortSignal,
    );
  }
}
