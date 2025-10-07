import { Component, input, output } from '@angular/core';
import { IonButton } from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-accept-decline-card',
  imports: [IonButton, TranslatePipe],
  templateUrl: './accept-decline-card.component.html',
  styleUrls: ['./accept-decline-card.component.scss'],
})
export class AcceptDeclineCardComponent {
  public id = input.required<string>();
  public showAcceptButton = input<boolean>(true);
  public showDeclineButton = input<boolean>(true);
  public showLeaveButton = input<boolean>(false);
  public showJoinButton = input<boolean>(false);
  public showDeleteButton = input<boolean>(false);

  public acceptId = output<string>();
  public declineId = output<string>();
  public joinId = output<string>();
  public deleteId = output<string>();
}
