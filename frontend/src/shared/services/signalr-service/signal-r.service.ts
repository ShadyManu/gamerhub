import { inject, Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { HubStore } from 'src/app/tabs/hub/hub.store';
import { UserStore } from 'src/app/tabs/user/user.store';
import { environment } from 'src/environments/environment';
import { Message } from 'src/shared/interfaces/chat.interfaces';

@Injectable()
export class SignalRService {
  private hubConnection: signalR.HubConnection | null = null;

  private readonly userStore = inject(UserStore);
  private readonly hubStore = inject(HubStore);
  private readonly chatHub = 'chat-hub';

  private buildConnection(sessionId: string) {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(
        `${environment.baseUrl}/${this.chatHub}?sessionId=${sessionId}&accessToken=${this.userStore.token()}`,
        {
          transport: signalR.HttpTransportType.WebSockets,
        },
      )
      .build();
  }

  public startConnection = (sessionId: string) => {
    if (this.hubConnection === null) {
      this.buildConnection(sessionId);
    }

    const hubConnectionState = this.hubConnection?.state;
    if (hubConnectionState === signalR.HubConnectionState.Connected) {
      this.joinSessionChat(sessionId);
      return;
    }

    this.hubConnection?.start().then(() => {
      this.joinSessionChat(sessionId);
    });
  };

  public stopConnection = () => {
    if (this.hubConnection?.state === signalR.HubConnectionState.Disconnected) {
      return;
    }

    return this.hubConnection?.stop();
  };

  public addMessageListener = () => {
    this.hubConnection?.on('ReceiveMessage', (message: Message) => {
      this.hubStore.addMessageToCollection(message);
    });
  };

  public sendMessage = (
    message: string,
    sessionId: string,
    pictureUrl: string | null,
  ) => {
    this.hubConnection
      ?.invoke('SendMessage', message, sessionId, pictureUrl)
      .catch((err) => console.error(err));
  };

  private readonly joinSessionChat = (sessionId: string) => {
    this.hubConnection?.invoke('JoinSessionChat', sessionId);
  };
}
