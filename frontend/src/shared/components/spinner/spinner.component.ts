import { Component, input } from '@angular/core';
import { IonSpinner } from '@ionic/angular/standalone';

@Component({
  selector: 'app-spinner',
  imports: [IonSpinner],
  template: `<div class="spinner">
    <ion-spinner [name]="type()" [color]="color()" />
  </div>`,
  styles: [
    `
      .spinner {
        display: flex;
        justify-content: center;
        align-items: center;
      }
    `,
  ],
})
export class SpinnerComponent {
  public type = input<SpinnerType>('circular');
  public color = input<string>('tertiary');
}

export type SpinnerType =
  | 'default'
  | 'dots'
  | 'lines'
  | 'lines-small'
  | 'lines-sharp'
  | 'lines-sharp-small'
  | 'bubbles'
  | 'circles'
  | 'circular'
  | 'crescent';
