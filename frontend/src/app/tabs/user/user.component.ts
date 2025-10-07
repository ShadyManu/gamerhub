import { IonContent, IonRouterOutlet } from '@ionic/angular/standalone';
import { Component } from '@angular/core';

@Component({
  selector: 'app-user',
  imports: [IonContent, IonRouterOutlet],
  template: `
    <ion-content color="dark" [scrollY]="false" [scrollX]="false">
      <ion-router-outlet></ion-router-outlet>
    </ion-content>
  `,
})
export class UserComponent {}
