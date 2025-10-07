import { inject, Injectable } from '@angular/core';
import {
  GameDetails,
  GamePreview,
} from 'src/shared/interfaces/game.interfaces';
import { toPromise } from 'src/shared/utilities/http-utilities';
import { ApiUtilsService } from '../api-utils/api-utils.service';

@Injectable({
  providedIn: 'root',
})
export class GameService {
  private readonly api = inject(ApiUtilsService);
  private readonly GAME_CONTROLLER = 'game';

  public getGamesPreviewsFilteredByName(
    name: string,
    skip: number | null,
    abortSignal?: AbortSignal,
  ): Promise<GamePreview[] | null> {
    return toPromise(
      this.api.query<GamePreview[]>(
        `${this.GAME_CONTROLLER}/previews?name=${name}&skip=${skip}`,
      ),
      abortSignal,
    );
  }

  public getGameDetails(
    id: string,
    appId: number,
    abortSignal?: AbortSignal,
  ): Promise<GameDetails | null> {
    return toPromise(
      this.api.query<GameDetails>(
        `${this.GAME_CONTROLLER}/game-details?id=${id}&appId=${appId}`,
      ),
      abortSignal,
    );
  }
}
