import { Routes } from '@angular/router';
import { authGuard } from 'src/shared/guards/auth.guard';

export const userRoutes: Routes = [
  {
    path: 'user',
    pathMatch: 'prefix',
    loadComponent: () =>
      import('./user.component').then((m) => m.UserComponent),
    children: [
      {
        path: '',
        pathMatch: 'prefix',
        redirectTo: 'profile',
      },
      {
        path: 'profile',
        pathMatch: 'full',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./pages/profile/profile.component').then(
            (m) => m.ProfileComponent,
          ),
      },
      {
        path: 'manage-account',
        pathMatch: 'full',
        canActivate: [authGuard],
        loadComponent: () =>
          import(
            './pages/profile/manage-account/manage-account.component'
          ).then((m) => m.ManageAccountComponent),
      },
      {
        path: 'help-center',
        pathMatch: 'full',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./pages/profile/help-center/help-center.component').then(
            (m) => m.HelpCenterComponent,
          ),
      },
      {
        path: 'privacy-policy',
        pathMatch: 'full',
        canActivate: [authGuard],
        loadComponent: () =>
          import(
            './pages/profile/privacy-policy/privacy-policy.component'
          ).then((m) => m.PrivacyPolicyComponent),
      },
      {
        path: 'auth',
        pathMatch: 'full',
        loadComponent: () =>
          import('./pages/auth/auth.component').then((m) => m.AuthComponent),
      },
    ],
  },
];
