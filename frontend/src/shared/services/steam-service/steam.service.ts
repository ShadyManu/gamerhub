import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import {
  GetSteamReviews,
  SteamReviews,
} from 'src/shared/interfaces/steam.interfaces';

@Injectable({
  providedIn: 'root',
})
export class SteamService {
  private readonly http = inject(HttpClient);
  private readonly STEAM_CONTROLLER = 'steam';

  public getGamePlayersCount(appId: number): Observable<number | null> {
    return this.http.get<number | null>(
      `${environment.baseUrl}/api/${this.STEAM_CONTROLLER}/${appId}`,
    );
  }

  public getGameReviews(
    getSteamReviews: GetSteamReviews,
  ): Observable<SteamReviews> {
    let url = `${environment.baseUrl}/api/${this.STEAM_CONTROLLER}/reviews`;

    return this.http.post<SteamReviews>(url, getSteamReviews);
  }
}
