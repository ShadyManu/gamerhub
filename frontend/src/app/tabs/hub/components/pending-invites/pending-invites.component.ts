import { Component, input, output } from '@angular/core';
import {
  IonAccordionGroup,
  IonAccordion,
  IonItem,
  IonLabel,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { InviteCardComponent } from '../invite-card/invite-card.component';
import { PendingInvite } from 'src/shared/interfaces/room.interfaces';

@Component({
  selector: 'app-pending-invites',
  imports: [
    TranslatePipe,
    IonLabel,
    IonItem,
    IonAccordion,
    IonAccordionGroup,
    InviteCardComponent,
  ],
  templateUrl: './pending-invites.component.html',
  styleUrls: ['./pending-invites.component.scss'],
})
export class PendingInvitesComponent {
  public pendingInvites = input.required<PendingInvite[]>();

  public acceptInvite = output<PendingInvite>();
  public declineInvite = output<PendingInvite>();
}
