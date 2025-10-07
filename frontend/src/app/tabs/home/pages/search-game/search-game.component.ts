import { IonContent } from '@ionic/angular/standalone';
import { Component, computed, inject, signal } from '@angular/core';
import { SearchBarComponent } from 'src/shared/components/search-bar/search-bar.component';
import { Router } from '@angular/router';
import { HomeStore } from '../../home.store';
import { CardComponent } from '../../components/card/card.component';
import { GamePreview } from 'src/shared/interfaces/game.interfaces';
import { CardSkeletonComponent } from 'src/shared/components/card-skeleton/card-skeleton.component';
import { NgIf } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { AlmostVisibleDirective } from 'src/shared/directives/almostVisible';
import { GameService } from 'src/shared/services/game-service/game.service';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { GAMES_CONSTRAINTS } from 'src/app/app.settings';

@Component({
  selector: 'app-search-game',
  imports: [
    SearchBarComponent,
    IonContent,
    CardComponent,
    CardSkeletonComponent,
    NgIf,
    TranslatePipe,
    AlmostVisibleDirective,
    SpinnerComponent,
  ],
  templateUrl: './search-game.component.html',
  styleUrls: ['./search-game.component.scss'],
})
export class SearchGameComponent {
  private readonly router = inject(Router);
  public readonly store = inject(HomeStore);
  private readonly gameService = inject(GameService);

  public isSearchResultLoading = signal<boolean>(false);

  public showSkeletons = computed(
    () => this.isSearchResultLoading() && this.store.skipNumResults() === 0,
  );

  public onSearchQuery(query: string) {
    this.store.updateQueryFilter(query);
    this.store.setSkipNumResults(0);
    this.store.updateFilteredGamePreviews([]);
    this.loadReviews();
  }

  private loadReviews() {
    this.isSearchResultLoading.set(true);

    const skipNumResults = this.store.skipNumResults();
    const query = this.store.queryFilter();
    if (
      query.length < GAMES_CONSTRAINTS.NAME.MIN_LENGTH ||
      query.length > GAMES_CONSTRAINTS.NAME.MAX_LENGTH
    ) {
      this.isSearchResultLoading.set(false);
      return;
    }

    const abortSignal = new AbortController().signal;
    this.gameService
      .getGamesPreviewsFilteredByName(query, skipNumResults, abortSignal)
      .then((gamePreviews) => {
        if (gamePreviews === null) {
          this.store.updateFilteredGamePreviews([]);
          return;
        }

        if (skipNumResults === 0) {
          this.store.updateFilteredGamePreviews(gamePreviews);
          return;
        }

        this.store.updateFilteredGamePreviews([
          ...(this.store.filteredGamePreviews() ?? []),
          ...gamePreviews,
        ]);
      })
      .finally(() => this.isSearchResultLoading.set(false));
  }

  public onLoadMoreResults() {
    const skip = this.store.filteredGamePreviews().length;
    if (skip % 10 !== 0) {
      return;
    }

    this.store.setSkipNumResults(skip);
    this.loadReviews();
  }

  public onCardSelected(event: {
    gamePreview: GamePreview;
    onlineCount: string | null;
  }) {
    this.store.updateSelectedGameIdAndAppIdAndOnlineCount(
      event.gamePreview.id,
      event.gamePreview.appId,
      event.onlineCount,
    );
    this.router.navigate([
      `/home/game-details/${event.gamePreview.id}/${event.gamePreview.appId}`,
    ]);
  }
}
