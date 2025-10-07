import { NgClass } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  input,
  OnInit,
} from '@angular/core';
import { IonIcon } from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { addIcons } from 'ionicons';
import {
  gameControllerOutline,
  homeOutline,
  personOutline,
} from 'ionicons/icons';

@Component({
  selector: 'app-tab-bar',
  imports: [NgClass, IonIcon, TranslatePipe],
  providers: [],
  templateUrl: './tab-bar.component.html',
  styleUrl: './tab-bar.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TabBarComponent implements OnInit {
  public icons = input.required<TabButton[]>();

  public selectedIcon = input<TabButton | null>(null);
  public _selectedIcon: TabButton | null = null;

  constructor() {
    /**
     * Any icons you want to use in your application
     * can be registered in app.component.ts and then
     * referenced by name anywhere in your application.
     */
    addIcons({ homeOutline, gameControllerOutline, personOutline });
  }

  ngOnInit(): void {
    if (this.selectedIcon()) {
      this._selectedIcon = this.selectedIcon();
    }

    if (this.selectedIcon()) return;

    this._selectedIcon = this.icons()[0];
  }

  public onIconClick(icon: TabButton): void {
    if (icon.isDisabled()) return;

    this._selectedIcon = icon;

    if (icon.onIconClick) {
      icon.onIconClick(icon);
    }
  }
}

export interface TabButton {
  id: number;
  icon: string;
  text: string;
  key: string;
  styleColor: string;
  isDisabled: () => boolean;
  route: string;
  onIconClick?: (icon: TabButton) => void;
}
