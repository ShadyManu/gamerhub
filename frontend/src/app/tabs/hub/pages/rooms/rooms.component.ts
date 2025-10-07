import {
  Component,
  computed,
  CUSTOM_ELEMENTS_SCHEMA,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import {
  IonContent,
  IonRefresher,
  IonRefresherContent,
  IonModal,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { PendingInvitesComponent } from '../../components/pending-invites/pending-invites.component';
import { RoomService } from 'src/shared/services/room-service/room.service';
import {
  PendingInvite,
  RespondRoomInvite,
  RoomPreview,
} from 'src/shared/interfaces/room.interfaces';
import { WillParticipateEnum } from 'src/shared/interfaces/backend.interfaces';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { RoomPreviewComponent } from '../../components/room-preview/room-preview.component';
import { Router } from '@angular/router';
import { EditRoomComponent } from '../../components/edit-room/edit-room.component';
import { HubStore } from '../../hub.store';

// import function to register Swiper custom elements
import { register } from 'swiper/element/bundle';
// register Swiper custom elements
register();

@Component({
  selector: 'app-rooms',
  imports: [
    IonModal,
    IonRefresherContent,
    IonRefresher,
    TranslatePipe,
    IonContent,
    PendingInvitesComponent,
    RoomPreviewComponent,
    SpinnerComponent,
    EditRoomComponent,
  ],
  templateUrl: './rooms.component.html',
  styleUrls: ['./rooms.component.scss'],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class RoomsComponent implements OnInit {
  private readonly roomService = inject(RoomService);
  private readonly router = inject(Router);
  public readonly hubStore = inject(HubStore);

  private readonly isInviteLoading = signal<boolean>(true);
  private readonly isMyRoomLoading = signal<boolean>(true);
  private readonly isJoinedRoomLoading = signal<boolean>(true);
  public readonly isPageLoading = computed(
    () => this.isInviteLoading() || this.isMyRoomLoading(),
  );

  public readonly presentingElement = document.querySelector('.ion-app');
  public roomToEdit = signal<RoomPreview | null>(null);

  public pendingInvites = signal<PendingInvite[] | null>(null);

  public ngOnInit(): void {
    this.refreshPage();
  }

  public refreshPage(event?: CustomEvent): void {
    this.loadPendingInvites(event);
    this.loadCreatedRooms(event);
    this.loadJoinedRooms(event);
  }

  private loadPendingInvites(event?: CustomEvent): void {
    this.roomService.getPendingInvites().then((pendingInvites) => {
      this.pendingInvites.set(pendingInvites);
      this.isInviteLoading.set(false);
      event?.detail.complete();
    });
  }

  private loadCreatedRooms(event?: CustomEvent): void {
    this.roomService.getRoomsByUser().then((myRooms) => {
      this.hubStore.setCreatedRoomPreviews(myRooms ?? []);
      this.isMyRoomLoading.set(false);
      event?.detail.complete();
    });
  }

  private loadJoinedRooms(event?: CustomEvent): void {
    this.roomService.getJoinedRooms().then((joinedRooms) => {
      this.hubStore.setJoinedRoomPreviews(joinedRooms ?? []);
      this.isJoinedRoomLoading.set(false);
      event?.detail.complete();
    });
  }

  public openEditRoomModal(room: RoomPreview) {
    this.roomToEdit.set(room);
    this.hubStore.openEditModal();
  }

  public joinRoom(room: RoomPreview) {
    this.router.navigateByUrl(`hub/sessions/${room.id}`);
  }

  public onAcceptInvite(pendingInvite: PendingInvite): void {
    const respondRoomInvite: RespondRoomInvite = {
      roomId: pendingInvite.roomId,
      action: WillParticipateEnum.Yes,
    };
    this.roomService.respondInvite(respondRoomInvite).then(async (res) => {
      if (!res) return;

      await this.removeInviteFromListWithAnimationDelay(pendingInvite.roomId);
      this.loadJoinedRooms();
    });
  }

  public leaveRoom(roomPreview: RoomPreview) {
    const respondRoomInvite: RespondRoomInvite = {
      roomId: roomPreview.id,
      action: WillParticipateEnum.No,
    };
    this.roomService.respondInvite(respondRoomInvite).then((res) => {
      if (!res) return;
      this.hubStore.removeJoinedRoomPreview(roomPreview.id);
    });
  }

  public async onDeclineInvite(pendingInvite: PendingInvite): Promise<void> {
    const respondRoomInvite: RespondRoomInvite = {
      roomId: pendingInvite.roomId,
      action: WillParticipateEnum.No,
    };
    await this.removeInviteFromListWithAnimationDelay(pendingInvite.roomId);
    this.roomService.respondInvite(respondRoomInvite);
  }

  private async removeInviteFromListWithAnimationDelay(id: string) {
    const acceptedInvite = this.pendingInvites()?.find((e) => e.roomId === id);
    if (acceptedInvite!.isRemoving !== undefined) {
      acceptedInvite!.isRemoving = true;
    }

    setTimeout(async () => {
      const updatedInvites = this.pendingInvites()!.filter(
        (e) => e.roomId !== id,
      );
      this.pendingInvites.set(updatedInvites);
    }, 600);
    await new Promise((resolve) => setTimeout(resolve, 600));
  }
}
