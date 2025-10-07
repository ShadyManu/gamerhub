import { IonButton, IonInput, IonIcon } from '@ionic/angular/standalone';
import { Component, computed, inject, output, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { CREATE_POLL_FORM_CONFIG } from 'src/app/app.settings';
import { PollService } from 'src/shared/services/poll-service/poll.service';
import { CreatePoll } from 'src/shared/interfaces/poll.interfaces';
import { HubStore } from '../../hub.store';
import { addIcons } from 'ionicons';
import { addCircleOutline, removeCircleOutline } from 'ionicons/icons';

@Component({
  selector: 'app-create-poll',
  imports: [IonIcon, IonButton, IonInput, TranslatePipe],
  templateUrl: './create-poll.component.html',
  styleUrls: ['./create-poll.component.scss'],
})
export class CreatePollComponent {
  public closeModal = output();

  private readonly pollService = inject(PollService);
  private readonly hubStore = inject(HubStore);

  private readonly isCreating = signal(false);
  public readonly CREATE_POLL_FORM = CREATE_POLL_FORM_CONFIG;

  public readonly question = signal<string>('');
  public readonly durationInHours = signal<number | null>(null);
  public readonly options = signal<string[]>(['', '']);
  public readonly isFormValid = computed(() => {
    // Check question validity
    const question = this.question();
    const isQuestionValid =
      question.length >= CREATE_POLL_FORM_CONFIG.QUESTION.MIN_CHARACTERS &&
      question.length <= CREATE_POLL_FORM_CONFIG.QUESTION.MAX_CHARACTERS;
    if (!isQuestionValid) return false;

    // Check duration in hours validity
    const duration = this.durationInHours();
    if (duration === null) return false;

    const isValidDuration =
      duration >= CREATE_POLL_FORM_CONFIG.END_DATE_IN_HOURS.MIN &&
      duration <= CREATE_POLL_FORM_CONFIG.END_DATE_IN_HOURS.MAX;
    if (!isValidDuration) return false;

    // Check options validity
    const options = this.options();
    const areMinAndMaxOptionsValid =
      options.length >= CREATE_POLL_FORM_CONFIG.OPTION.MIN_COUNT &&
      options.length <= CREATE_POLL_FORM_CONFIG.OPTION.MAX_COUNT;
    if (!areMinAndMaxOptionsValid) return false;

    const areOptionsValid = options.every(
      (option) =>
        option.length >= CREATE_POLL_FORM_CONFIG.OPTION.MIN_CHARACTERS &&
        option.length <= CREATE_POLL_FORM_CONFIG.OPTION.MAX_CHARACTERS,
    );

    return areOptionsValid;
  });

  constructor() {
    addIcons({
      addCircleOutline,
      removeCircleOutline,
    });
  }

  public updateDuration(event: Event) {
    const inputValue = (event.target as HTMLInputElement).value;
    const parsedValue = inputValue ? parseInt(inputValue, 10) : 1;
    this.durationInHours.set(parsedValue);
  }

  public updateOption(index: number, event: Event) {
    const inputValue = (event.target as HTMLInputElement).value;
    this.options.update((prev) => {
      const newOptions = [...prev];
      newOptions[index] = inputValue;
      return newOptions;
    });
  }

  public addOption() {
    if (this.isCreating()) return;

    const options = this.options();
    if (options.length >= CREATE_POLL_FORM_CONFIG.OPTION.MAX_COUNT) return;

    this.options.update((prev) => [...prev, '']);
  }

  public removeOption(index: number) {
    if (this.isCreating()) return;

    const options = this.options();
    if (options.length <= CREATE_POLL_FORM_CONFIG.OPTION.MIN_COUNT) return;

    this.options.update((prev) => prev.filter((_, i) => i !== index));
  }

  public onSubmit() {
    const sessionId = this.hubStore.session()?.id;
    if (this.isCreating() || !this.isFormValid() || !sessionId) {
      return;
    }
    const durationInHours = this.durationInHours();
    if (durationInHours === null) return;

    this.isCreating.set(true);

    const createPoll: CreatePoll = {
      question: this.question(),
      options: this.options(),
      sessionId: sessionId,
      canUsersVoteMultipleOptions: false,
      durationInHours: durationInHours,
    };
    this.pollService
      .createPoll(createPoll)
      .then((res) => {
        if (!res) return;

        this.hubStore.addPoll(res);
        this.question.set('');
        this.durationInHours.set(null);
        this.options.set(['', '']);
      })
      .finally(() => {
        this.isCreating.set(false);
        this.closeModal.emit();
      });
  }
}
