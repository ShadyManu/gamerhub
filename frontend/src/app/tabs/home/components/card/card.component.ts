import { NgIf, NgStyle } from '@angular/common';
import { Component, inject, input, output, signal } from '@angular/core';
import { IonCard, IonIcon, IonRippleEffect } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { closeCircle, ellipse } from 'ionicons/icons';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { AlmostVisibleDirective } from 'src/shared/directives/almostVisible';
import { GamePreview } from 'src/shared/interfaces/game.interfaces';
import { DecodeHtmlPipe } from 'src/shared/pipes/decode-html.pipe';
import { SteamService } from 'src/shared/services/steam-service/steam.service';

@Component({
  selector: 'app-card',
  imports: [
    IonCard,
    IonIcon,
    DecodeHtmlPipe,
    AlmostVisibleDirective,
    SpinnerComponent,
    NgStyle,
    NgIf,
    IonRippleEffect,
  ],
  templateUrl: './card.component.html',
  styleUrls: ['./card.component.scss'],
})
export class CardComponent {
  private readonly steamService = inject(SteamService);

  public gamePreview = input.required<GamePreview>();

  public isLast = input.required<boolean>();
  public loadMoreResults = output<void>();

  public cardSelected = output<{
    gamePreview: GamePreview;
    onlineCount: string | null;
  }>();

  public onlineCount = signal<string | null>(null);

  private dataLoaded = false;

  public isOnlineCountLoading = signal<boolean>(true);
  public isImageLoading = signal<boolean>(true);

  constructor() {
    addIcons({ ellipse, closeCircle });
  }

  public onCardSelected() {
    this.cardSelected.emit({
      gamePreview: this.gamePreview(),
      onlineCount: this.onlineCount(),
    });
  }

  public onVisibilityChange(isVisible: boolean) {
    this.checkIfLoadMoreResults(isVisible);

    if (!isVisible || this.dataLoaded) return;

    this.dataLoaded = true;

    this.loadRealImage();

    this.steamService.getGamePlayersCount(this.gamePreview().appId).subscribe({
      next: (count) => {
        this.onlineCount.set(count != null ? count.toLocaleString() : null);
        this.isOnlineCountLoading.set(false);
      },
      error: () => this.onlineCount.set(null),
    });
  }

  private checkIfLoadMoreResults(isVisible: boolean) {
    if (
      !isVisible ||
      this.gamePreview().hasBeenPushedToLoadMoreResults ||
      !this.isLast()
    )
      return;

    this.gamePreview().hasBeenPushedToLoadMoreResults = true;
    this.loadMoreResults.emit();
  }

  private loadRealImage() {
    const img = new Image();
    img.onload = () => {
      this.isImageLoading.set(false);
    };
    img.src = this.gamePreview().imageUrl;
  }
}
