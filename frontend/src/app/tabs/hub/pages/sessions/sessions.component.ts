import { Component, inject, Input, signal } from '@angular/core';
import { SessionService } from 'src/shared/services/session-service/session.service';
import {
  IonContent,
  IonRefresher,
  IonRefresherContent,
  RefresherEventDetail,
  IonModal,
  IonFab,
  IonFabButton,
  IonIcon,
  NavController,
} from '@ionic/angular/standalone';
import { IonRefresherCustomEvent } from '@ionic/core';
import { TranslatePipe } from '@ngx-translate/core';
import { HubStore } from '../../hub.store';
import { addIcons } from 'ionicons';
import { add } from 'ionicons/icons';
import { CreateSessionComponent } from '../../components/create-session/create-session.component';
import { SessionCardComponent } from '../../components/session-card/session-card.component';
import {
  RespondSessionInvite,
  SessionPreview,
} from 'src/shared/interfaces/session.interfaces';
import { WillParticipateEnum } from 'src/shared/interfaces/backend.interfaces';
import { LocalDatePipe } from 'src/shared/pipes/local-date.pipe';

@Component({
  selector: 'app-sessions',
  imports: [
    IonIcon,
    IonFabButton,
    IonFab,
    IonModal,
    IonRefresherContent,
    IonRefresher,
    IonContent,
    TranslatePipe,
    CreateSessionComponent,
    LocalDatePipe,
    SessionCardComponent,
  ],
  templateUrl: './sessions.component.html',
  styleUrls: ['./sessions.component.scss'],
})
export class SessionsComponent {
  @Input() private set roomId(roomId: string) {
    this._roomId = roomId;
  }
  public _roomId!: string;

  private readonly sessionService = inject(SessionService);
  public readonly hubStore = inject(HubStore);
  private readonly navCtrl = inject(NavController);

  public readonly presentingElement = document.querySelector('.ion-app');

  public readonly todayDate = new Date().toDateString();

  constructor() {
    addIcons({
      add,
    });
  }

  public ngOnInit(): void {
    this.loadSessions();
  }

  private loadSessions(): void {
    this.sessionService.getSessions(this._roomId).then((sessions) => {
      this.hubStore.setSessionPreviews(sessions ?? []);
    });
  }

  public refreshPage($event: IonRefresherCustomEvent<RefresherEventDetail>) {
    this.loadSessions();
    $event.detail.complete();
  }

  public declineSession(session: SessionPreview): void {
    const respondSessionInvite: RespondSessionInvite = {
      sessionId: session.id,
      action: WillParticipateEnum.No,
    };
    this.sessionService.respondInvite(respondSessionInvite).then((res) => {
      if (!res) return;

      const updatedSession = {
        ...session,
        willParticipate: WillParticipateEnum.No,
      };
      this.hubStore.updateSession(updatedSession);
      if (session.willParticipate === WillParticipateEnum.Yes) {
        // Decrese participants count
        this.hubStore.decreaseParticipantsCount(session.id);
      }
    });
  }

  public deleteSession($event: SessionPreview) {
    this.sessionService.deleteSession($event.id).then((res) => {
      if (!res) return;

      this.hubStore.removeSession($event.id);
    });
  }

  public acceptSession(session: SessionPreview): void {
    const respondSessionInvite: RespondSessionInvite = {
      sessionId: session.id,
      action: WillParticipateEnum.Yes,
    };
    this.sessionService.respondInvite(respondSessionInvite).then((res) => {
      if (!res) return;

      const updatedSession = {
        ...session,
        willParticipate: WillParticipateEnum.Yes,
      };
      // Increase participants count
      this.hubStore.updateSession(updatedSession);
      this.hubStore.increaseParticipantsCount(session.id);
    });
  }

  public enterSession(session: SessionPreview) {
    this.navCtrl.navigateForward(['hub', 'session', session.id]);
  }
}
