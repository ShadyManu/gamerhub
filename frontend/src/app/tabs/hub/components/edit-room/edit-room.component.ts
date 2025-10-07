import { Component, inject, input, OnInit, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import {
  EditRoom,
  RoomParticipant,
  RoomPreview,
} from 'src/shared/interfaces/room.interfaces';
import {
  IonInput,
  IonItem,
  IonChip,
  IonAvatar,
  IonIcon,
  IonLabel,
  IonButton,
  IonList,
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  addCircleSharp,
  closeCircle,
  closeOutline,
  personCircleOutline,
  refreshOutline,
} from 'ionicons/icons';
import { RoomService } from 'src/shared/services/room-service/room.service';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  EDIT_ROOM_FORM_CONFIG,
  REGISTER_FORM_CONFIG,
} from 'src/app/app.settings';
import { HubStore } from '../../hub.store';
import { WillParticipateEnum } from 'src/shared/interfaces/backend.interfaces';

@Component({
  selector: 'app-edit-room',
  imports: [
    IonList,
    IonButton,
    IonLabel,
    IonIcon,
    IonAvatar,
    IonChip,
    IonItem,
    IonInput,
    IonList,
    TranslatePipe,
    ReactiveFormsModule,
  ],
  templateUrl: './edit-room.component.html',
  styleUrls: ['./edit-room.component.scss'],
})
export class EditRoomComponent implements OnInit {
  public roomPreview = input<RoomPreview | null>();

  private readonly roomService = inject(RoomService);
  private readonly hubStore = inject(HubStore);

  public pendings = signal<RoomParticipant[] | null>(null);
  public participants = signal<RoomParticipant[] | null>(null);
  public inviting = signal<string[]>([]);

  // Key is participant id, value is boolean (true if participant is selected, false if removed)
  public pendingLegends = signal<{ [key: string]: boolean }>({});
  public participantLegends = signal<{ [key: string]: boolean }>({});

  public readonly roomNameControl = new FormControl('', [
    Validators.required,
    Validators.minLength(EDIT_ROOM_FORM_CONFIG.ROOM_NAME.MIN_CHARACTERS),
    Validators.maxLength(EDIT_ROOM_FORM_CONFIG.ROOM_NAME.MAX_CHARACTERS),
  ]);
  public readonly usernameControl = new FormControl('', [
    Validators.required,
    Validators.minLength(REGISTER_FORM_CONFIG.USERNAME.MIN_CHARACTERS),
    Validators.maxLength(REGISTER_FORM_CONFIG.USERNAME.MAX_CHARACTERS),
  ]);
  public usernames = signal<string[]>([]);

  constructor() {
    addIcons({
      closeOutline,
      personCircleOutline,
      refreshOutline,
      addCircleSharp,
      closeCircle,
    });
  }

  public ngOnInit(): void {
    this.getParticipants();
    const roomName = this.roomPreview()?.name;
    if (!roomName) return;

    this.roomNameControl.setValue(this.roomPreview()!.name);
  }

  public addUsername() {
    if (this.usernameControl.invalid) return;

    const username = this.usernameControl.value;
    if (!username) return;

    const usernames = [...this.usernames(), username];
    const uniqueUsernames = new Set(usernames);
    this.usernames.set([...uniqueUsernames]);
    this.usernameControl.reset();
  }
  public removeUsername(username: string) {
    this.usernames.set(this.usernames().filter((u) => u !== username));
  }

  private getParticipants(): void {
    if (!this.roomPreview()) return;

    this.roomService
      .getRoomParticipants(this.roomPreview()!.id)
      .then((players) => {
        if (!players) return;

        const participants = players.filter(
          (participant) =>
            participant.willParticipate === WillParticipateEnum.Yes,
        );
        this.participants.set(participants);
        const participantLegends: { [key: string]: boolean } = {};
        this.participants()?.forEach((participant) => {
          participantLegends[participant.username] = true;
        });
        this.participantLegends.set(participantLegends);

        const pendings = players.filter(
          (participant) =>
            participant.willParticipate === WillParticipateEnum.Pending,
        );
        this.pendings.set(pendings);
        const pendingLegends: { [key: string]: boolean } = {};
        this.pendings()?.forEach((participant) => {
          pendingLegends[participant.username] = true;
        });
        this.pendingLegends.set(pendingLegends);
      });
  }

  public togglePending(participantUsername: string): void {
    this.pendingLegends.set({
      ...this.pendingLegends(),
      [participantUsername]: !this.pendingLegends()[participantUsername],
    });
  }

  public toggleParticipant(participantUsername: string): void {
    this.participantLegends.set({
      ...this.participantLegends(),
      [participantUsername]: !this.participantLegends()[participantUsername],
    });
  }

  public onSubmit() {
    const newRoomName = this.roomNameControl.value;
    if (!newRoomName) return;

    const usersToRemove = Object.keys(this.participantLegends()).filter(
      (key) => !this.participantLegends()[key],
    );
    const pendingToRemove = Object.keys(this.pendingLegends()).filter(
      (key) => !this.pendingLegends()[key],
    );
    const editRoom: EditRoom = {
      roomId: this.roomPreview()!.id,
      roomName: newRoomName,
      usersToAdd: this.usernames(),
      usersToRemove: [...usersToRemove, ...pendingToRemove],
    };
    this.roomService.editRoom(editRoom).then((res) => {
      if (res) {
        this.hubStore.editRoomPreview({
          ...this.roomPreview()!,
          name: newRoomName,
        });

        this.roomNameControl.reset();
        this.usernameControl.reset();
        this.usernames.set([]);
      }
      this.hubStore.closeEditModal();
    });
  }

  public onDeleteRoom() {
    this.roomService.deleteRoom(this.roomPreview()!.id).then((res) => {
      if (res) {
        this.hubStore.removeCreatedRoomPreview(this.roomPreview()!.id);
      }
      this.hubStore.closeEditModal();
    });
  }
}
