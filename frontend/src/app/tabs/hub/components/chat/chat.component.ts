import {
  Component,
  effect,
  ElementRef,
  inject,
  OnDestroy,
  signal,
  ViewChild,
} from '@angular/core';
import { SignalRService } from 'src/shared/services/signalr-service/signal-r.service';
import { HubStore } from '../../hub.store';
import {
  IonContent,
  IonIcon,
  IonAvatar,
  IonProgressBar,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  chevronDownOutline,
  closeOutline,
  imageOutline,
  sendOutline,
} from 'ionicons/icons';
import { TranslatePipe } from '@ngx-translate/core';
import { LocalDatePipe } from 'src/shared/pipes/local-date.pipe';
import { UserStore } from 'src/app/tabs/user/user.store';
import { AlmostVisibleDirective } from 'src/shared/directives/almostVisible';
import {
  MAX_MESSAGE_LENGTH,
  MAX_PICTURE_SIZE,
  VALID_IMAGE_TYPES,
} from 'src/app/app.settings';
import { ChatService } from 'src/shared/services/chat-service/chat.service';
import { SessionFileResource } from 'src/shared/interfaces/session.interfaces';

@Component({
  selector: 'app-chat',
  imports: [
    IonProgressBar,
    IonAvatar,
    IonContent,
    IonIcon,
    TranslatePipe,
    LocalDatePipe,
    AlmostVisibleDirective,
  ],
  templateUrl: './chat.component.html',
  styleUrls: ['./chat.component.scss'],
})
export class ChatComponent implements OnDestroy {
  @ViewChild('scrollContainer')
  private readonly scrollContainer: ElementRef | null = null;

  @ViewChild('fileInput') fileInput!: ElementRef;

  private readonly signalRService = inject(SignalRService);
  private readonly chatService = inject(ChatService);

  public readonly hubStore = inject(HubStore);
  private readonly userStore = inject(UserStore);

  public formData: FormData | null = null;
  public readonly sessionFileResource = signal<SessionFileResource | null>(
    null,
  );
  public readonly disableSendButton = signal(false);
  public readonly isPictureLoading = signal(false);

  constructor() {
    addIcons({
      closeOutline,
      sendOutline,
      imageOutline,
      chevronDownOutline,
      picture: '/src/assets/icons/picture.svg',
    });

    // This effect is used to reset the formData when the component is initialized
    effect(() => {
      this.hubStore.session();
      this.formData = null;
    });

    // This effect is used to scroll to the bottom of the chat when a new message is received
    effect(() => {
      const messages = this.hubStore.messageCollection()?.messages;
      if (
        !messages ||
        messages.length === 0 ||
        messages[messages.length - 1].username?.toLowerCase() !==
          this.userStore.username()?.toLowerCase()
      ) {
        return;
      }

      setTimeout(() => {
        this.scrollToBottom(true);
      }, 200);
    });

    setTimeout(() => {
      this.scrollToBottom(false);
    }, 50);
  }

  public onMessageVisibilityChange(
    isVisible: boolean,
    messageTimestamp: string,
    isRead: boolean,
  ): void {
    if (!isVisible || isRead) return;

    this.hubStore.markMessageAsRead(messageTimestamp);
  }

  public scrollToBottom(smooth: boolean): void {
    if (!this.scrollContainer) {
      return;
    }
    const container = this.scrollContainer.nativeElement;
    container.scrollTo({
      top: container.scrollHeight,
      behavior: smooth ? 'smooth' : 'auto',
    });
  }

  public sendMessage(
    message: string | null | undefined,
    input: HTMLTextAreaElement,
  ): void {
    if (this.disableSendButton()) return;

    if (
      (!message || message.length > MAX_MESSAGE_LENGTH) &&
      !this.sessionFileResource()
    )
      return;

    const sessionId = this.hubStore.session()?.id;
    if (!sessionId) {
      return;
    }

    this.signalRService.sendMessage(
      message ?? '',
      sessionId,
      this.sessionFileResource()?.url ?? null,
    );
    input.value = '';
    this.sessionFileResource.set(null);
    this.resizeTextarea(input);
  }

  public resizeTextarea(element: HTMLTextAreaElement): void {
    element.style.height = 'auto';
    element.style.height = `${Math.min(element.scrollHeight, 150)}px`;
  }

  // Upload image to the chat
  public triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  public onFileSelected(event: any) {
    const file = event.target.files[0];
    if (
      !file ||
      !VALID_IMAGE_TYPES.includes(file.type) ||
      file.size > MAX_PICTURE_SIZE
    ) {
      return;
    }

    this.uploadPicture(file);
  }
  private async uploadPicture(file: File) {
    if (!file || !VALID_IMAGE_TYPES.includes(file.type)) {
      return;
    }

    if (this.sessionFileResource() !== null) {
      await this.chatService.deleteChatPicture(
        this.sessionFileResource()!.sessionId,
        this.sessionFileResource()!.id,
      );
      this.hubStore.removeSessionFileResource(this.sessionFileResource()!);
      this.sessionFileResource.set(null);
    }

    this.isPictureLoading.set(true);
    this.disableSendButton.set(true);
    this.formData = new FormData();
    this.formData?.append('file', file, file.name);
    this.formData?.append('sessionId', this.hubStore.session()?.id ?? '');
    this.chatService
      .uploadChatPicture(this.formData)
      .then((res) => {
        if (!res) {
          return;
        }
        this.sessionFileResource.set(res);
        this.hubStore.addSessionFileResource(res);
      })
      .finally(() => {
        this.formData = null;
        this.disableSendButton.set(false);
      });
  }

  public removeImage() {
    const sessionFileResourceId = this.sessionFileResource()?.id;
    if (!sessionFileResourceId) return;

    this.chatService
      .deleteChatPicture(
        this.hubStore.session()?.id ?? '',
        sessionFileResourceId,
      )
      .finally(() => {
        this.hubStore.removeSessionFileResource(this.sessionFileResource()!);
        this.sessionFileResource.set(null);
      });
  }

  public async ngOnDestroy() {
    const sessionFileResource = this.sessionFileResource();
    if (sessionFileResource) {
      this.hubStore.removeSessionFileResource(sessionFileResource);
      await this.chatService.deleteChatPicture(
        sessionFileResource.sessionId,
        sessionFileResource.id,
      );
    }
    this.signalRService.stopConnection();
  }
}
