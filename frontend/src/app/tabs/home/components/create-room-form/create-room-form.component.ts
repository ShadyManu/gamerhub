import {
  Component,
  effect,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  IonInput,
  IonItem,
  IonChip,
  IonIcon,
  IonLabel,
  IonButton,
  IonList,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { addIcons } from 'ionicons';
import { addCircleSharp } from 'ionicons/icons';
import {
  EDIT_ROOM_FORM_CONFIG,
  REGISTER_FORM_CONFIG,
} from 'src/app/app.settings';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { CreateRoom } from 'src/shared/interfaces/game.interfaces';
import { RoomService } from 'src/shared/services/room-service/room.service';

@Component({
  selector: 'app-create-room-form',
  imports: [
    IonList,
    IonButton,
    IonLabel,
    IonIcon,
    IonChip,
    IonItem,
    IonInput,
    ReactiveFormsModule,
    TranslatePipe,
    SpinnerComponent,
  ],
  templateUrl: './create-room-form.component.html',
  styleUrls: ['./create-room-form.component.scss'],
})
export class CreateRoomFormComponent {
  public gameId = input.required<string>();
  public canCreate = input.required<boolean>();

  public isInputFocused = output<boolean>();

  private readonly roomService = inject(RoomService);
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

  public isLoading = signal<boolean>(false);
  public isCreated = signal<boolean>(false);
  public isError = signal<boolean>(false);

  constructor() {
    addIcons({
      addCircleSharp,
    });

    effect(() => {
      const isCreated = this.isCreated();
      if (isCreated) {
        this.roomNameControl.disable();
        this.usernameControl.disable();
      } else {
        this.roomNameControl.enable();
        this.usernameControl.enable();
      }
    });
  }

  public addUsername() {
    if (this.isCreated()) return;

    this.isInputFocused.emit(true);
    if (this.usernameControl.invalid) return;

    const username = this.usernameControl.value;
    if (!username) return;

    this.usernames.set([...this.usernames(), username]);
    this.usernameControl.reset();
  }

  public removeUsername(username: string) {
    this.isInputFocused.emit(true);
    this.usernames.set(this.usernames().filter((u) => u !== username));
  }

  public createRoom() {
    if (this.isCreated()) return;

    const roomName = this.roomNameControl.value;
    if (!roomName) return;

    this.isLoading.set(true);
    const createRoom: CreateRoom = {
      gameId: this.gameId(),
      name: roomName,
      invitedUsernames: this.usernames(),
    };
    this.roomService
      .createRoom(createRoom)
      .then((res) => {
        if (!res) {
          this.isError.set(true);
          setTimeout(() => this.isError.set(false), 3000);
          return;
        }

        this.isCreated.set(true);
        this.roomNameControl.reset();
        this.usernameControl.reset();
        this.usernames.set([]);
        this.isInputFocused.emit(false);
      })
      .finally(() => {
        this.isLoading.set(false);
      });
  }
}
