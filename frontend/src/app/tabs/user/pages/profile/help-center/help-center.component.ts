import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  IonRouterOutlet,
  IonContent,
  IonInput,
  IonTextarea,
  IonButton,
  IonItem,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { FEEDBACK_FORM_CONFIG } from 'src/app/app.settings';
import { CreateFeedback } from 'src/shared/interfaces/feedback.interfaces';
import { FeedbackService } from 'src/shared/services/feedback-service/feedback.service';

@Component({
  selector: 'app-help-center',
  imports: [
    IonItem,
    IonButton,
    IonTextarea,
    IonInput,
    IonContent,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './help-center.component.html',
  styleUrls: ['./help-center.component.scss'],
})
export class HelpCenterComponent {
  private readonly ionicRouter = inject(IonRouterOutlet);
  private readonly feedbackService = inject(FeedbackService);
  private readonly formBuilder = inject(FormBuilder);

  private readonly isSendingFeedback = signal(false);
  public readonly isFeedbackSent = signal(false);

  public readonly MIN_TITLE_LENGTH = FEEDBACK_FORM_CONFIG.TITLE.MIN_CHARACTERS;
  public readonly MAX_TITLE_LENGTH = FEEDBACK_FORM_CONFIG.TITLE.MAX_CHARACTERS;
  public readonly MIN_MESSAGE_LENGTH =
    FEEDBACK_FORM_CONFIG.MESSAGE.MIN_CHARACTERS;
  public readonly MAX_MESSAGE_LENGTH =
    FEEDBACK_FORM_CONFIG.MESSAGE.MAX_CHARACTERS;

  public feedbackForm = this.formBuilder.group({
    title: [
      '',
      [
        Validators.required,
        Validators.minLength(this.MIN_TITLE_LENGTH),
        Validators.maxLength(this.MAX_TITLE_LENGTH),
      ],
    ],
    message: [
      '',
      [
        Validators.required,
        Validators.minLength(this.MIN_MESSAGE_LENGTH),
        Validators.maxLength(this.MAX_MESSAGE_LENGTH),
      ],
    ],
  });

  public onSubmitFeedback(): void {
    if (this.feedbackForm.invalid || this.isSendingFeedback()) {
      return;
    }

    const title = this.feedbackForm.get('title')?.value;
    const message = this.feedbackForm.get('message')?.value;
    if (!title || !message) {
      return;
    }

    this.isSendingFeedback.set(true);
    this.feedbackForm.disable();
    const createFeedback: CreateFeedback = {
      title,
      message,
    };
    this.feedbackService
      .createFeedback(createFeedback)
      .then((response) => {
        if (!response) {
          return;
        }

        this.isFeedbackSent.set(true);
        this.feedbackForm.reset();
      })
      .finally(() => {
        this.isSendingFeedback.set(false);
        this.feedbackForm.enable();
      });
  }

  public ionViewDidEnter(): void {
    this.ionicRouter.swipeGesture = true;
  }
  public ionViewDidLeave(): void {
    this.ionicRouter.swipeGesture = false;

    if (this.isFeedbackSent()) {
      this.isFeedbackSent.set(false);
      this.feedbackForm.reset();
    }
  }
}
