import {
  Component,
  computed,
  effect,
  inject,
  Input,
  OnInit,
  signal,
} from '@angular/core';
import { NgStyle } from '@angular/common';
import { IonContent, IonButton, IonIcon } from '@ionic/angular/standalone';
import { DecodeHtmlPipe } from 'src/shared/pipes/decode-html.pipe';
import { HomeStore } from '../../home.store';
import { GameDetailsHeaderComponent } from '../../components/game-details-header/game-details-header.component';
import { addIcons } from 'ionicons';
import { closeCircle, ellipse } from 'ionicons/icons';
import { SteamService } from 'src/shared/services/steam-service/steam.service';
import { ReviewComponent } from '../../components/review/review.component';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { GetSteamReviews } from 'src/shared/interfaces/steam.interfaces';
import { TranslatePipe } from '@ngx-translate/core';
import { SECONDS_TO_LOCK_REFRESH_ICON } from 'src/app/app.settings';
import { CreateRoomFormComponent } from '../../components/create-room-form/create-room-form.component';
import { UserStore } from 'src/app/tabs/user/user.store';
import { RoomService } from 'src/shared/services/room-service/room.service';

@Component({
  selector: 'app-game-details',
  imports: [
    IonContent,
    NgStyle,
    DecodeHtmlPipe,
    GameDetailsHeaderComponent,
    ReviewComponent,
    IonButton,
    IonIcon,
    SpinnerComponent,
    TranslatePipe,
    CreateRoomFormComponent,
    SpinnerComponent,
  ],
  templateUrl: './game-details.component.html',
  styleUrls: ['./game-details.component.scss'],
})
export class GameDetailsComponent implements OnInit {
  @Input()
  set gameId(gameId: string) {
    if (this.store.selectedGameDetails()) return;

    this.store.updateSelectedGameId(gameId);
  }
  @Input()
  set appId(appId: string) {
    if (this.store.selectedGameDetails()) return;

    const parseAppIdToNumber = parseInt(appId, 10);
    if (isNaN(parseAppIdToNumber)) return;

    this.store.updateSelectedAppId(parseAppIdToNumber);
  }

  public isHubInputFocused = signal(false);

  public setIsHubInputFocused(isFocused: boolean): void {
    this.isHubInputFocused.set(isFocused);
    this.gameDetailsHeaderHeight.set(isFocused ? '0%' : '60%');
    this.buttonsContainerHeight.set(isFocused ? '0rem' : '3.5rem');
  }

  public gameDetailsHeaderHeight = signal<GameDetailsHeight>('60%');
  public buttonsContainerHeight = signal<ButtonsContainerHeight>('3.5rem');
  public descriptionReviewsHeight = signal<DescriptionReviewsHeight>(
    `calc(100% - 60% - 3.5rem);`,
  );

  public readonly store = inject(HomeStore);
  public readonly userStore = inject(UserStore);
  private readonly steamService = inject(SteamService);
  private readonly roomService = inject(RoomService);

  public selectedButton: 'Description' | 'Reviews' | 'Hub' = 'Description';

  public areReviewsLoading = signal(false);
  public isPlayerCountLoading = signal(false);
  public disableRefreshIcon = signal(false);
  public isRefreshIconDisabled = computed(
    () =>
      this.store.selectedGameOnlineCount() === null ||
      this.isPlayerCountLoading() ||
      this.disableRefreshIcon(),
  );
  public canCreate = signal(true);

  constructor() {
    addIcons({
      'refresh-arrows': 'assets/icons/refresh-arrows.svg',
      ellipse,
      closeCircle,
    });

    effect(() => {
      const gameDetailsHeight = this.gameDetailsHeaderHeight();
      const buttonsContainerHeight = this.buttonsContainerHeight();
      this.descriptionReviewsHeight.set(
        `calc(100% - ${gameDetailsHeight} - ${buttonsContainerHeight});`,
      );
    });
  }

  public ngOnInit(): void {
    // If the game details are loaded but the online count is not, fetch the online count
    // This happen when the user refreshes the page from web browser
    if (
      this.store.selectedGameOnlineCount() === null &&
      this.store.selectedAppId() !== null
    ) {
      this.fetchPlayersCount();
    }

    if (this.selectedButton !== 'Reviews') return;
    this.loadReviews();
  }

  public loadReviews(): void {
    const appId = this.store.selectedAppId();
    if (!appId) return;

    const cursor = this.store.selectedGameSteamReviews()?.cursor ?? null;

    this.fetchReviews(appId, cursor);
  }

  public onShowReviewsClick(): void {
    this.clickOnButton('Reviews', false);

    this.loadReviews();
  }

  public clickOnButton(
    button: 'Description' | 'Reviews' | 'Hub',
    isDisabled: boolean,
  ): void {
    if (isDisabled) return;

    if (button === 'Hub') {
      this.setCanCreateButton();
    }
    this.selectedButton = button;
  }

  private setCanCreateButton(): void {
    this.roomService.canCreateRoom(this.store.selectedGameId()).then((res) => {
      this.canCreate.set(res ?? false);
    });
  }

  public fetchPlayersCount(): void {
    this.isPlayerCountLoading.set(true);

    this.steamService
      .getGamePlayersCount(this.store.selectedAppId()!)
      .subscribe({
        next: (count) => {
          this.store.updateSelectedOnlineCount(
            count != null ? count.toLocaleString() : null,
          );
        },
        complete: () => {
          this.disableRefreshIcon.set(true);
          this.isPlayerCountLoading.set(false);

          setTimeout(() => {
            this.disableRefreshIcon.set(false);
          }, SECONDS_TO_LOCK_REFRESH_ICON * 1000);
        },
      });
  }

  private fetchReviews(appId: number, cursor: string | null): void {
    this.areReviewsLoading.set(true);
    const getSteamReviews: GetSteamReviews = {
      appId,
      cursor,
    };

    this.steamService.getGameReviews(getSteamReviews).subscribe({
      next: (reviews) => {
        this.store.updateSelectedGamesSteamReviews(reviews, reviews?.cursor);
      },
      complete: () => {
        this.areReviewsLoading.set(false);
      },
    });
  }
}

type GameDetailsHeight = `${number}%`;
type ButtonsContainerHeight = `${number}rem`;
type DescriptionReviewsHeight =
  `calc(100% - ${GameDetailsHeight} - ${ButtonsContainerHeight});`;
