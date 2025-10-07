import {
  Component,
  CUSTOM_ELEMENTS_SCHEMA,
  effect,
  inject,
  input,
  OnInit,
  output,
  signal,
} from '@angular/core';
import {
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonButton,
  IonRippleEffect,
  IonItem,
} from '@ionic/angular/standalone';

// import function to register Swiper custom elements
import { register } from 'swiper/element/bundle';
import { HubStore } from '../../hub.store';
import { UserStore } from 'src/app/tabs/user/user.store';
import { AnswerPoll, Poll } from 'src/shared/interfaces/poll.interfaces';
import { TranslatePipe } from '@ngx-translate/core';
import { PollService } from 'src/shared/services/poll-service/poll.service';
// register Swiper custom elements
register();

@Component({
  selector: 'app-poll-preview',
  imports: [
    IonButton,
    IonCardContent,
    IonCardTitle,
    IonCardHeader,
    IonCard,
    IonRippleEffect,
    IonItem,
    TranslatePipe,
  ],
  templateUrl: './poll-preview.component.html',
  styleUrls: ['./poll-preview.component.scss'],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class PollPreviewComponent implements OnInit {
  public poll = input.required<Poll>();

  private readonly userStore = inject(UserStore);
  private readonly pollService = inject(PollService);

  public readonly hubStore = inject(HubStore);

  public readonly initialSelectedOptions = signal<string[]>([]);
  public readonly selectedOptions = signal<string[]>([]);

  public readonly isVoteDisabled = signal<boolean>(true);
  private readonly _ = effect(() => {
    const initialSelectedOptions = this.initialSelectedOptions();
    const selectedOptions = this.selectedOptions();

    const isVoteDisabled =
      JSON.stringify(initialSelectedOptions) ===
      JSON.stringify(selectedOptions);
    this.isVoteDisabled.set(isVoteDisabled);
  });

  public ngOnInit(): void {
    const poll = this.hubStore
      .polls()
      .find((poll) => poll.id === this.poll().id);
    if (!poll) return;

    const myUsername = this.userStore.username();
    const options = poll.options;
    const selectedIds: string[] = [];
    options.forEach((option) => {
      const answers = option.answers;
      const myAnswers = answers.filter(
        (answer) => answer.username === myUsername,
      );
      if (myAnswers.length === 0) return;

      selectedIds.push(option.id);
    });
    this.initialSelectedOptions.set(selectedIds);
    this.selectedOptions.set(selectedIds);
  }

  public selectOption(option: string) {
    if (!this.poll().canUsersVoteMultipleOptions) {
      this.selectedOptions.set([option]);
      return;
    }

    if (this.selectedOptions().includes(option)) {
      this.selectedOptions.set(
        this.selectedOptions().filter((o) => o !== option),
      );
    } else {
      this.selectedOptions.set([...this.selectedOptions(), option]);
    }
  }

  public vote() {
    if (this.isVoteDisabled()) return;

    const selectedOptions = this.selectedOptions();
    if (selectedOptions.length === 0) return;
    const pollId = this.poll().id;

    const answerPoll: AnswerPoll = {
      pollId,
      pollOptionIds: selectedOptions,
    };
    this.pollService.answerPoll(answerPoll).then((res) => {
      if (!res) return;

      this.hubStore.updatePoll(res);
      this.initialSelectedOptions.set(selectedOptions);
    });
  }
}
