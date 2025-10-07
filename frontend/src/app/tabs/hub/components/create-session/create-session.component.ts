import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  IonButton,
  IonItem,
  IonInput,
  IonDatetime,
  IonList,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { CREATE_SESSION_FORM_CONFIG } from 'src/app/app.settings';
import { CreateSession } from 'src/shared/interfaces/session.interfaces';
import { SessionService } from 'src/shared/services/session-service/session.service';
import { dateRangeValidator } from 'src/shared/validators/date-range.validator';
import { HubStore } from '../../hub.store';
import { addDays, format } from 'date-fns';

@Component({
  selector: 'app-create-session',
  imports: [
    IonList,
    IonDatetime,
    IonInput,
    IonItem,
    IonButton,
    TranslatePipe,
    ReactiveFormsModule,
  ],
  templateUrl: './create-session.component.html',
  styleUrls: ['./create-session.component.scss'],
})
export class CreateSessionComponent {
  public roomId = input.required<string>();

  private readonly fb = inject(FormBuilder);
  private readonly sessionService = inject(SessionService);
  private readonly hubStore = inject(HubStore);

  public MAX_NAME_LENGTH =
    CREATE_SESSION_FORM_CONFIG.SESSION_NAME.MAX_CHARACTERS;

  public getLocalTimeAsUTCISOString(daysToAdd?: number): string {
    let localDate = new Date();
    if (daysToAdd) {
      localDate = addDays(localDate, daysToAdd);
    }
    return format(localDate, "yyyy-MM-dd'T'HH:mm:ss.SSS'Z'");
  }

  public readonly today = this.getLocalTimeAsUTCISOString();
  public minEndDate = signal<string>(this.getLocalTimeAsUTCISOString());
  public maxEndDate = signal<string>(
    this.getLocalTimeAsUTCISOString(
      CREATE_SESSION_FORM_CONFIG.END_DATE_MAX_DAYS_AFTER_TODAY,
    ),
  );

  public readonly createSessionForm = this.fb.group({
    name: [
      '',
      [Validators.required, Validators.maxLength(this.MAX_NAME_LENGTH)],
    ],
    startDate: [new Date().toISOString(), Validators.required],
    endDate: [
      new Date().toISOString(),
      [Validators.required, dateRangeValidator],
    ],
  });

  constructor() {
    this.createSessionForm.get('startDate')?.valueChanges.subscribe((value) => {
      if (!value) return;
      this.updateMinAndMaxDates();
    });
  }

  private updateMinAndMaxDates(): void {
    const start = new Date();
    start.setDate(
      start.getDate() +
        CREATE_SESSION_FORM_CONFIG.END_DATE_MAX_DAYS_AFTER_TODAY,
    );
    this.maxEndDate.set(start.toISOString());

    const value = this.createSessionForm.get('startDate')?.value;
    if (!value) return;
    this.minEndDate.set(value);
    this.createSessionForm.get('endDate')?.setValue(value);
    this.createSessionForm.get('endDate')?.updateValueAndValidity();
  }

  public onSubmit(): void {
    if (this.createSessionForm.invalid) {
      return;
    }

    const { name, startDate, endDate } = this.createSessionForm.value;
    if (!name || !startDate || !endDate) return;

    const createSession: CreateSession = {
      roomId: this.roomId(),
      name,
      startDate: startDate,
      endDate: endDate,
    };
    this.sessionService.createSession(createSession).then((res) => {
      if (!res) {
        return;
      }

      this.hubStore.addSessionPreview(res);
      this.hubStore.closeCreateSessionModal();
    });
  }
}
