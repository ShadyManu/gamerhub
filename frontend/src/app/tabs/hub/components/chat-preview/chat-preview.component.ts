import { IonAvatar } from '@ionic/angular/standalone';
import { Component, inject } from '@angular/core';
import { HubStore } from '../../hub.store';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-chat-preview',
  imports: [IonAvatar, TranslatePipe],
  templateUrl: './chat-preview.component.html',
  styleUrls: ['./chat-preview.component.scss'],
})
export class ChatPreviewComponent {
  public readonly hubStore = inject(HubStore);
}
