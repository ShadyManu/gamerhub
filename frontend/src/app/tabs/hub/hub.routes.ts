import { Routes } from '@angular/router';
import { authGuard } from 'src/shared/guards/auth.guard';
import { HubStore } from './hub.store';
import { SignalRService } from 'src/shared/services/signalr-service/signal-r.service';

export const hubRoutes: Routes = [
  {
    path: 'hub',
    pathMatch: 'prefix',
    canActivate: [authGuard],
    providers: [HubStore, SignalRService],
    loadComponent: () => import('./hub.component').then((m) => m.HubComponent),
    children: [
      {
        path: '',
        pathMatch: 'prefix',
        redirectTo: 'rooms',
      },
      {
        path: 'rooms',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/rooms/rooms.component').then((m) => m.RoomsComponent),
      },
      {
        path: 'sessions/:roomId',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/sessions/sessions.component').then(
            (m) => m.SessionsComponent,
          ),
      },
      {
        path: 'session/:sessionId',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/sessions/session/session.component').then(
            (m) => m.SessionComponent,
          ),
      },
      {
        path: 'session/:sessionId/chat',
        pathMatch: 'full',
        loadComponent: () =>
          import('./components/chat/chat.component').then(
            (m) => m.ChatComponent,
          ),
      },
    ],
  },
];
