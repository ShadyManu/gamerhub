import { Component, input, output } from '@angular/core';
import { IonImg } from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { PendingInvite } from 'src/shared/interfaces/room.interfaces';
import { AcceptDeclineCardComponent } from '../accept-decline-card/accept-decline-card.component';

@Component({
  selector: 'app-invite-card',
  imports: [TranslatePipe, IonImg, AcceptDeclineCardComponent],
  templateUrl: './invite-card.component.html',
  styleUrls: ['./invite-card.component.scss'],
})
export class InviteCardComponent {
  public pendingInvite = input.required<PendingInvite>();

  public acceptInvite = output<PendingInvite>();
  public declineInvite = output<PendingInvite>();
}
