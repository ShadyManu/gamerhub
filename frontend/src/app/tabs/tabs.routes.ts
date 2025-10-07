import { Routes } from '@angular/router';
import { TabsComponent } from './tabs.component';
import { homeRoutes } from './home/home.routes';
import { userRoutes } from './user/user.routes';
import { hubRoutes } from './hub/hub.routes';

export const routes: Routes = [
  {
    path: '',
    component: TabsComponent,
    children: [
      ...homeRoutes,
      ...hubRoutes,
      ...userRoutes,
      {
        path: '**',
        pathMatch: 'full',
        redirectTo: 'home',
      },
    ],
  },
];
