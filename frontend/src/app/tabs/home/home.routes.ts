import { Routes } from '@angular/router';
import { HomeStore } from './home.store';

export const homeRoutes: Routes = [
  {
    path: 'home',
    pathMatch: 'prefix',
    providers: [HomeStore],
    children: [
      {
        path: '',
        pathMatch: 'prefix',
        redirectTo: 'search-game',
      },
      {
        path: 'search-game',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/search-game/search-game.component').then(
            (m) => m.SearchGameComponent,
          ),
      },
      {
        path: 'game-details/:gameId/:appId',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/game-details/game-details.component').then(
            (m) => m.GameDetailsComponent,
          ),
      },
    ],
  },
];
