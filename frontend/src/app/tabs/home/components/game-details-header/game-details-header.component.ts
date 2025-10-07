import { IonIcon, IonButton, NavController } from '@ionic/angular/standalone';
import { Component, inject, input } from '@angular/core';
import { addIcons } from 'ionicons';
import {
  arrowBackOutline,
  calendar,
  codeWorking,
  documentText,
  star,
} from 'ionicons/icons';
import { GameDetails } from 'src/shared/interfaces/game.interfaces';
import { TranslatePipe } from '@ngx-translate/core';
import { HomeStore } from '../../home.store';

@Component({
  selector: 'app-game-details-header',
  imports: [IonIcon, IonButton, TranslatePipe],
  templateUrl: './game-details-header.component.html',
  styleUrls: ['./game-details-header.component.scss'],
})
export class GameDetailsHeaderComponent {
  public readonly navCtrl = inject(NavController);
  public readonly store = inject(HomeStore);

  public gameDetails = input.required<GameDetails | null | undefined>();

  constructor() {
    addIcons({
      arrowBackOutline,
      star,
      codeWorking,
      documentText,
      calendar,
    });
  }
}
