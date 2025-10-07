import { Component, inject } from '@angular/core';
import { IonContent, IonRouterOutlet } from '@ionic/angular/standalone';
import { HomeStore } from './home.store';

@Component({
  selector: 'app-home',
  imports: [IonContent, IonRouterOutlet],
  template: `
    <ion-content color="dark" [scrollY]="false" [scrollX]="false">
      <ion-router-outlet></ion-router-outlet>
    </ion-content>
  `,
})
export class HomeComponent {
  public readonly store = inject(HomeStore);
}
