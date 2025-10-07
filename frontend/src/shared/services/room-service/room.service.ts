import {
  EditRoom,
  PendingInvite,
  RemoveUsersFromRoom,
  RespondRoomInvite,
  RoomParticipant,
} from './../../interfaces/room.interfaces';
import { inject, Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { CreateRoom } from 'src/shared/interfaces/game.interfaces';
import { RoomPreview } from 'src/shared/interfaces/room.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';
import { ApiUtilsService } from '../api-utils/api-utils.service';

@Injectable({
  providedIn: 'root',
})
export class RoomService {
  private readonly api = inject(ApiUtilsService);
  private readonly ROOM_CONTROLLER = 'room';

  // GET
  public getRoomsByUser(
    abortSignal?: AbortSignal,
  ): Promise<RoomPreview[] | null> {
    return toPromise(
      this.api.query<RoomPreview[]>(`${this.ROOM_CONTROLLER}`),
      abortSignal,
    );
  }
  public getPendingInvites(
    abortSignal?: AbortSignal,
  ): Promise<PendingInvite[] | null> {
    return toPromise(
      this.api.query<PendingInvite[]>(
        `${this.ROOM_CONTROLLER}/pending-invites`,
      ),
      abortSignal,
    );
  }
  public getJoinedRooms(
    abortSignal?: AbortSignal,
  ): Promise<RoomPreview[] | null> {
    return toPromise(
      this.api.query<RoomPreview[]>(`${this.ROOM_CONTROLLER}/joined`),
      abortSignal,
    );
  }
  public getRoomParticipants(
    roomId: string,
    abortSignal?: AbortSignal,
  ): Promise<RoomParticipant[] | null> {
    return toPromise(
      this.api.query<RoomParticipant[]>(
        `${this.ROOM_CONTROLLER}/${roomId}/participants`,
      ),
      abortSignal,
    );
  }
  public canCreateRoom(
    gameId: string,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.query<boolean>(`${this.ROOM_CONTROLLER}/can-create/${gameId}`),
      abortSignal,
    );
  }

  // POST
  public createRoom(
    createRoom: CreateRoom,
    abortSignal?: AbortSignal,
  ): Promise<string | null> {
    return toPromise(
      this.api.request<string>(`${this.ROOM_CONTROLLER}`, createRoom),
      abortSignal,
    );
  }

  // PATCH
  public respondInvite(
    respondRoomInvite: RespondRoomInvite,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.patch<boolean>(
        `${this.ROOM_CONTROLLER}/respond-invite`,
        respondRoomInvite,
      ),
      abortSignal,
    );
  }
  public editRoom(
    inviteUsersToRoom: EditRoom,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.patch<boolean>(
        `${this.ROOM_CONTROLLER}/edit`,
        inviteUsersToRoom,
      ),
      abortSignal,
    );
  }

  // DELETE
  public deleteRoom(
    roomId: string,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.delete<boolean>(`${this.ROOM_CONTROLLER}/${roomId}`),
      abortSignal,
    );
  }
  public removeUsers(
    removeUsersFromRoom: RemoveUsersFromRoom,
    abortSignal?: AbortSignal,
  ): Promise<boolean | null> {
    return toPromise(
      this.api.request<boolean>(
        `${environment.baseUrl}/${this.ROOM_CONTROLLER}/remove-users`,
        removeUsersFromRoom,
      ),
      abortSignal,
    );
  }
}
