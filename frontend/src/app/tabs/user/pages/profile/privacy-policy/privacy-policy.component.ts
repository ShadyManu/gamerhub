import { NgFor } from '@angular/common';
import { Component, inject } from '@angular/core';
import {
  IonNote,
  IonRouterOutlet,
  IonContent,
  IonCard,
  IonCardHeader,
  IonCardContent,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-privacy-policy',
  imports: [
    IonCard,
    IonContent,
    IonNote,
    IonCardHeader,
    IonCardContent,
    TranslatePipe,
    NgFor,
  ],
  templateUrl: './privacy-policy.component.html',
  styleUrls: ['./privacy-policy.component.scss'],
})
export class PrivacyPolicyComponent {
  private readonly ionicRouter = inject(IonRouterOutlet);

  public ionViewDidEnter(): void {
    this.ionicRouter.swipeGesture = true;
  }
  public ionViewDidLeave(): void {
    this.ionicRouter.swipeGesture = false;
  }
}
