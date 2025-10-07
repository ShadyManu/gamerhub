import {
  NavController,
  IonContent,
  IonAvatar,
  IonRefresher,
  IonRefresherContent,
  IonModal,
  IonButton,
} from '@ionic/angular/standalone';
import {
  Component,
  CUSTOM_ELEMENTS_SCHEMA,
  inject,
  Input,
  signal,
} from '@angular/core';
import { SessionService } from 'src/shared/services/session-service/session.service';
import { HubStore } from '../../../hub.store';
import { TranslatePipe } from '@ngx-translate/core';
import { GalleryComponent } from '../../../components/gallery/gallery.component';
import { SessionFileResource } from 'src/shared/interfaces/session.interfaces';
import { SignalRService } from 'src/shared/services/signalr-service/signal-r.service';
import { IonRefresherCustomEvent, RefresherEventDetail } from '@ionic/core';
import { ChatService } from 'src/shared/services/chat-service/chat.service';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { RoleEnum } from 'src/shared/interfaces/backend.interfaces';
import { PollPreviewComponent } from '../../../components/poll-preview/poll-preview.component';

// import function to register Swiper custom elements
import { register } from 'swiper/element/bundle';
import { addIcons } from 'ionicons';
import { addOutline } from 'ionicons/icons';
import { CreatePollComponent } from '../../../components/create-poll/create-poll.component';
import { ChatPreviewComponent } from '../../../components/chat-preview/chat-preview.component';
// register Swiper custom elements
register();

@Component({
  selector: 'app-session',
  imports: [
    IonRefresherContent,
    IonRefresher,
    IonAvatar,
    IonContent,
    TranslatePipe,
    GalleryComponent,
    SpinnerComponent,
    PollPreviewComponent,
    IonButton,
    IonModal,
    CreatePollComponent,
    ChatPreviewComponent,
  ],
  templateUrl: './session.component.html',
  styleUrls: ['./session.component.scss'],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class SessionComponent {
  @Input() private set sessionId(sessionId: string) {
    this._sessionId = sessionId;
    this.loadFullSession();
  }

  private readonly sessionService = inject(SessionService);
  private readonly navCtrl = inject(NavController);
  private readonly signalRService = inject(SignalRService);
  private readonly chatService = inject(ChatService);

  public readonly hubStore = inject(HubStore);

  public readonly ROLE_ENUM = RoleEnum;

  public readonly presentingElement = document.querySelector('.ion-app');
  public readonly isModalOpen = signal(false);
  public readonly selectedFileResource = signal<SessionFileResource | null>(
    null,
  );
  public readonly isCreatePollModalOpen = signal<boolean>(false);

  public readonly isChatLoading = signal(false);

  private _sessionId!: string;

  constructor() {
    addIcons({
      addOutline,
    });
  }

  public async refreshPage(
    $event: IonRefresherCustomEvent<RefresherEventDetail>,
  ) {
    await this.loadFullSession();
    $event.detail.complete();
  }

  private async loadFullSession(): Promise<void> {
    this.isChatLoading.set(true);

    // Load full session details
    this.sessionService.getSession(this._sessionId).then((session) => {
      if (!session) {
        this.navCtrl.navigateBack(['/tabs/hub/sessions']);
        return;
      }

      this.hubStore.setSession(session);
      this.initChat();
    });
  }

  private async initChat() {
    await this.fetchMessageCollection();
    this.signalRService.startConnection(this.hubStore.session()!.id);
    this.signalRService.addMessageListener();

    this.isChatLoading.set(false);
  }

  private async fetchMessageCollection() {
    const sessionId = this.hubStore.session()!.id;
    await this.chatService.getSessionMessages(sessionId).then((res) => {
      this.hubStore.setMessageCollection(res);
    });
  }

  public openLiveChat() {
    this.navCtrl.navigateForward(['hub', 'session', this._sessionId, 'chat']);
  }

  public handleClickOnImage($event: SessionFileResource) {
    this.selectedFileResource.set($event);
    this.isModalOpen.set(true);
  }
}
