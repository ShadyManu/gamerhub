import { Component, input, output } from '@angular/core';
import { RoomPreview } from 'src/shared/interfaces/room.interfaces';
import { IonCard, IonImg, IonIcon, IonButton } from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { addIcons } from 'ionicons';
import {
  chevronBackOutline,
  chevronForwardOutline,
  createOutline,
  gameControllerOutline,
  peopleOutline,
} from 'ionicons/icons';

@Component({
  selector: 'app-room-preview',
  imports: [IonButton, IonIcon, TranslatePipe, IonImg, IonCard],
  templateUrl: './room-preview.component.html',
  styleUrls: ['./room-preview.component.scss'],
})
export class RoomPreviewComponent {
  public roomPreview = input.required<RoomPreview>();
  public isVerticalLayout = input.required<boolean>();

  public readonly onEditButtonClick = output<RoomPreview>();
  public readonly onJoinButtonClick = output<RoomPreview>();
  public readonly onLeaveButtonClick = output<RoomPreview>();

  constructor() {
    addIcons({
      gameControllerOutline,
      createOutline,
      chevronForwardOutline,
      chevronBackOutline,
      peopleOutline,
    });
  }
}
