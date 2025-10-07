import { Component, input, output, signal } from '@angular/core';
import { addIcons } from 'ionicons';
import { person, thumbsDown, thumbsUp, timeOutline } from 'ionicons/icons';
import { AlmostVisibleDirective } from 'src/shared/directives/almostVisible';
import { SteamReview } from 'src/shared/interfaces/steam.interfaces';
import { IonAvatar, IonIcon } from '@ionic/angular/standalone';
import { DecodeHtmlPipe } from 'src/shared/pipes/decode-html.pipe';
import { NgStyle } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-review',
  imports: [
    IonAvatar,
    IonIcon,
    DecodeHtmlPipe,
    AlmostVisibleDirective,
    NgStyle,
    TranslatePipe,
  ],
  templateUrl: './review.component.html',
  styleUrls: ['./review.component.scss'],
})
export class ReviewComponent {
  public review = input.required<SteamReview>();
  public isLast = input.required<boolean>();
  public loadMoreReviews = output<void>();

  constructor() {
    addIcons({
      thumbsUp,
      thumbsDown,
      timeOutline,
      person,
    });
  }

  public onVisibilityChange(isVisible: boolean) {
    if (
      this.review().hasBeenPushedToLoadNewReviews ||
      !this.isLast() ||
      !isVisible
    )
      return;

    this.review().hasBeenPushedToLoadNewReviews = true;
    this.loadMoreReviews.emit();
  }
}
