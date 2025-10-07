import { Component, input, output, signal } from '@angular/core';
import { IonIcon, IonRippleEffect } from '@ionic/angular/standalone';
import { SessionPreview } from 'src/shared/interfaces/session.interfaces';
import { AcceptDeclineCardComponent } from '../accept-decline-card/accept-decline-card.component';
import { addIcons } from 'ionicons';
import { closeCircle, stopCircleOutline } from 'ionicons/icons';
import {
  RoleEnum,
  WillParticipateEnum,
} from 'src/shared/interfaces/backend.interfaces';
import { LocalDatePipe } from 'src/shared/pipes/local-date.pipe';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-session-card',
  imports: [
    IonRippleEffect,
    IonIcon,
    AcceptDeclineCardComponent,
    LocalDatePipe,
    TranslatePipe,
  ],
  templateUrl: './session-card.component.html',
  styleUrls: ['./session-card.component.scss'],
})
export class SessionCardComponent {
  public session = input.required<SessionPreview>();

  public acceptSession = output<SessionPreview>();
  public declineSession = output<SessionPreview>();
  public enterSession = output<SessionPreview>();
  public deleteSession = output<SessionPreview>();

  public WILL_PARTICIPATE_ENUM = WillParticipateEnum;
  public ROLE_ENUM = RoleEnum;
  public isOpen = signal<boolean>(false);

  constructor() {
    addIcons({
      stopCircleOutline,
      closeCircle,
      checkmark: 'assets/icons/checkmark.svg',
      locked: 'assets/icons/locked.svg',
      'start-time': 'assets/icons/start-time.svg',
    });
  }

  public toggleIsOpen(): void {
    this.isOpen.set(!this.isOpen());
  }

  public emitAcceptSession(): void {
    this.acceptSession.emit(this.session());
    this.isOpen.set(false);
  }

  public emitDeclineSession(): void {
    this.declineSession.emit(this.session());
    this.isOpen.set(false);
  }

  public emitJoinSession(): void {
    this.enterSession.emit(this.session());
  }

  public emitDeleteSession(): void {
    this.deleteSession.emit(this.session());
    this.isOpen.set(false);
  }
}
