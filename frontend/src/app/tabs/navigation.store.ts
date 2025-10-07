import { computed, inject, InjectionToken } from '@angular/core';
import {
  patchState,
  signalStore,
  withMethods,
  withProps,
  withState,
} from '@ngrx/signals';

type NavigationState = {
  home: string;
  hub: string;
  profile: string;
};

const initialState: NavigationState = {
  home: 'home',
  hub: 'hub',
  profile: 'user',
};

const NAVIGATION_STATE = new InjectionToken<NavigationState>(
  'NavigationState',
  {
    factory: () => initialState,
  },
);

export const NavigationStore = signalStore(
  { providedIn: 'root' },
  withState(() => inject(NAVIGATION_STATE)),
  withProps(() => ({})),
  withProps((store) => ({
    homeLastRoute: computed(() => store.home),
    hubLastRoute: computed(() => store.hub),
    profileLastRoute: computed(() => store.profile),
  })),
  withMethods((store) => ({
    setHomeRoute(route: string): void {
      patchState(store, { home: route });
    },
    setHubRoute(route: string): void {
      patchState(store, { hub: route });
    },
    setProfileRoute(route: string): void {
      patchState(store, { profile: route });
    },
  })),
);
