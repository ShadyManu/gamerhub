import {
  patchState,
  signalStore,
  withComputed,
  withMethods,
  withProps,
  withState,
} from '@ngrx/signals';
import { computed, inject, InjectionToken, resource } from '@angular/core';
import { GameService } from 'src/shared/services/game-service/game.service';
import { GamePreview } from 'src/shared/interfaces/game.interfaces';
import { SteamReviews } from 'src/shared/interfaces/steam.interfaces';

type HomeState = {
  queryFilter: string;
  selectedGameId: string;
  selectedAppId: number | null;
  selectedGameOnlineCount: string | null;
  selectedGameSteamReviews: SteamReviews | null;
  skipNumResults: number;
  filteredGamePreviews: GamePreview[];
};

const initialState: HomeState = {
  queryFilter: '',
  selectedGameId: '',
  selectedAppId: null,
  selectedGameOnlineCount: null,
  selectedGameSteamReviews: null,
  skipNumResults: 0,
  filteredGamePreviews: [],
};

const HOME_STATE = new InjectionToken<HomeState>('HomeState', {
  factory: () => initialState,
});

export const HomeStore = signalStore(
  withState(() => inject(HOME_STATE)),
  withProps(() => ({
    _gameService: inject(GameService),
  })),
  withProps((store) => ({
    _selectedGameDetailsResource: resource({
      request: () => ({
        gameId: store.selectedGameId(),
        appId: store.selectedAppId(),
      }),
      loader: (loaderParams) => {
        const gameId = loaderParams.request.gameId;
        if (!gameId) return Promise.resolve(null);

        const appId = loaderParams.request.appId;
        if (!appId) return Promise.resolve(null);

        const abortSignal = loaderParams.abortSignal;
        return store._gameService.getGameDetails(gameId, appId, abortSignal);
      },
    }),
  })),
  withProps((store) => ({
    selectedGameDetailsResource:
      store._selectedGameDetailsResource.asReadonly(),
  })),
  withComputed((store) => ({
    selectedGameDetails: computed(() =>
      store._selectedGameDetailsResource.value(),
    ),
    selectedReviews: computed(() => store.selectedGameSteamReviews()?.reviews),
  })),
  withMethods((store) => ({
    updateQueryFilter(query: string) {
      patchState(store, {
        queryFilter: query,
      });
    },
    updateFilteredGamePreviews(gamePreviews: GamePreview[]) {
      patchState(store, {
        filteredGamePreviews: gamePreviews.map((game) => {
          return {
            ...game,
            smallDescription: game.smallDescription
              ? game.smallDescription
              : '-',
            imageUrl:
              game.imageUrl ?? '/assets/images/no-game-image-placeholder.jpg',
            hasBeenPushedToLoadMoreResults: false,
          } as GamePreview;
        }),
      });
    },
    updateSelectedGameIdAndAppIdAndOnlineCount(
      gameId: string,
      appId: number,
      onlineCount: string | null,
    ) {
      patchState(store, {
        selectedGameId: gameId,
        selectedAppId: appId,
        selectedGameOnlineCount: onlineCount,
        queryFilter: store.queryFilter(),
        selectedGameSteamReviews: null,
      });
    },
    updateSelectedGameId(gameId: string) {
      patchState(store, {
        selectedGameId: gameId,
      });
    },
    updateSelectedAppId(appId: number) {
      patchState(store, {
        selectedAppId: appId,
      });
    },
    updateSelectedOnlineCount(onlineCount: string | null) {
      patchState(store, {
        selectedGameOnlineCount: onlineCount,
      });
    },
    updateSelectedGamesSteamReviews(
      steamReviews: SteamReviews | null,
      cursor: string | null = null,
    ) {
      if (steamReviews === null) {
        patchState(store, {
          selectedGameSteamReviews: null,
        });
      }
      // If cursor is null, it means that we are fetching the first page of reviews
      // So we should replace the current reviews with the new ones
      else if (!cursor) {
        patchState(store, {
          selectedGameSteamReviews: steamReviews,
        });
      }
      // If cursor is not null, it means that we are fetching the next page of reviews
      // So we should append the new reviews to the current ones
      else {
        const updatedReviews = [
          ...(store.selectedGameSteamReviews()?.reviews ?? []),
          ...steamReviews.reviews.map((r) => ({
            ...r,
            hasBeenPushedToLoadNewReviews: false,
          })),
        ];
        // Remove duplicates and keep the review that has been pushed to load new reviews (to avoid loops of refreshing)
        const uniqueReviews = Array.from(
          updatedReviews
            .reduce((map, review) => {
              const existingReview = map.get(review.profileSteamId);

              if (!existingReview || review.hasBeenPushedToLoadNewReviews) {
                map.set(review.profileSteamId, review);
              }

              return map;
            }, new Map())
            .values(),
        );

        patchState(store, {
          selectedGameSteamReviews: {
            ...steamReviews,
            cursor,
            reviews: uniqueReviews,
          },
        });
      }
    },
    setSkipNumResults(skipNumResults: number) {
      patchState(store, {
        skipNumResults,
      });
    },
  })),
);
