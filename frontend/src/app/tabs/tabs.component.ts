import { Component, effect, inject, signal } from '@angular/core';
import {
  IonTabs,
  IonTabBar,
  IonContent,
  IonToast,
} from '@ionic/angular/standalone';
import { NavigationEnd, Router } from '@angular/router';
import {
  TabButton,
  TabBarComponent,
} from 'src/shared/components/tab-bar/tab-bar.component';
import { UserStore } from './user/user.store';
import { NavigationStore } from './navigation.store';
import { TOAST_DURATION } from '../app.settings';

@Component({
  selector: 'app-tabs',
  imports: [IonTabs, IonTabBar, IonContent, IonToast, TabBarComponent],
  template: `
    <ion-content [scrollY]="false" class="ion-app">
      <ion-tabs>
        <ion-tab-bar slot="bottom" [mode]="'md'" color="dark">
          @if (icons().length > 0) {
            <app-tab-bar [icons]="icons()" [selectedIcon]="selectedIcon" />
          }
        </ion-tab-bar>
      </ion-tabs>
    </ion-content>
    <ion-toast
      [isOpen]="isToastOpen()"
      [message]="toastMessage()"
      [color]="'danger'"
      swipeGesture="vertical"
      position="bottom"
    />
  `,
})
export class TabsComponent {
  private readonly router = inject(Router);
  private readonly userStore = inject(UserStore);
  private readonly navigationStore = inject(NavigationStore);

  private readonly isHubDisabled = signal<boolean>(false);

  public readonly isToastOpen = signal(false);
  public readonly toastMessage = this.userStore.errorMessage;

  public icons = signal<TabButton[]>([]);
  public selectedIcon: TabButton | null = null;

  constructor() {
    const icons = [
      {
        id: 0,
        icon: 'home-outline',
        text: '',
        key: 'TABS.HOME',
        styleColor: '#fff',
        isDisabled: () => false,
        route: 'home',
        onIconClick: () => {
          const lastRoute = this.navigationStore.homeLastRoute();
          this.router.navigateByUrl(lastRoute());
        },
      },
      {
        id: 1,
        icon: 'game-controller-outline',
        text: '',
        key: 'TABS.HUB',
        styleColor: '#fff',
        isDisabled: () => this.isHubDisabled(),
        route: 'hub',
        onIconClick: (icon: TabButton) => {
          const lastRoute = this.navigationStore.hubLastRoute();
          this.router.navigateByUrl(lastRoute());
        },
      },
      {
        id: 2,
        icon: 'person-outline',
        text: '',
        key: 'TABS.PROFILE',
        styleColor: '#fff',
        isDisabled: () => false,
        route: 'user',
        onIconClick: (icon: TabButton) => {
          const lastRoute = this.navigationStore.profileLastRoute();
          this.router.navigateByUrl(lastRoute());
        },
      },
    ] as TabButton[];

    const currentRoute = this.router.url.split('/')[1];
    this.selectedIcon =
      icons.find(
        (i) => i.route?.toLowerCase() === currentRoute.toLowerCase(),
      ) ?? null;

    this.icons.set(icons);
    this.startRouteSubscription();

    effect(() => {
      const token = this.userStore.token();
      if (token) {
        setTimeout(() => {
          this.isHubDisabled.set(false);
        }, 2000);
      } else {
        this.isHubDisabled.set(true);
      }
    });

    // Handle toast message
    // when error message is set in the store
    // show the toast for a duration and then hide it
    // and clear the error message in the store
    effect(() => {
      const errorMessage = this.userStore.errorMessage();
      if (!errorMessage) {
        this.isToastOpen.set(false);
        return;
      }

      this.isToastOpen.set(true);
      setTimeout(() => {
        this.isToastOpen.set(false);
        this.userStore.setErrorMessage(null);
      }, TOAST_DURATION);
    });
  }

  public startRouteSubscription(): void {
    this.router.events.subscribe((event) => {
      if (event instanceof NavigationEnd) {
        const newPrefixUrl = event.urlAfterRedirects.split('/')[1];

        switch (newPrefixUrl) {
          case 'home':
            this.navigationStore.setHomeRoute(event.urlAfterRedirects);
            break;
          case 'hub':
            this.navigationStore.setHubRoute(event.urlAfterRedirects);
            break;
          case 'user':
            this.navigationStore.setProfileRoute(event.urlAfterRedirects);
            break;
          default:
            break;
        }
      }
    });
  }
}
