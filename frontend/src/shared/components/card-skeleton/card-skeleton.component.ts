import { Component, effect, input } from '@angular/core';
import {
  IonList,
  IonListHeader,
  IonSkeletonText,
  IonThumbnail,
} from '@ionic/angular/standalone';

@Component({
  selector: 'app-card-skeleton',
  imports: [IonList, IonListHeader, IonSkeletonText, IonThumbnail],
  templateUrl: './card-skeleton.component.html',
  styleUrls: ['./card-skeleton.component.scss'],
})
export class CardSkeletonComponent {
  public quantity = input.required<number>();
  public _quantity = [];

  constructor() {
    effect(() => {
      this._quantity = Array.from({ length: this.quantity() });
    });
  }
}
