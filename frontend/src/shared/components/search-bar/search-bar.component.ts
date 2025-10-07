import { Component, input, output } from '@angular/core';
import { IonSearchbar } from '@ionic/angular/standalone';

@Component({
  selector: 'app-search-bar',
  imports: [IonSearchbar],
  providers: [],
  templateUrl: './search-bar.component.html',
})
export class SearchBarComponent {
  public searchPlaceholder = input.required<string>();

  public searchQuery = output<string>();
  public _searchValue: string = '';

  public handleInput(event: Event): void {
    const target = event.target as HTMLIonSearchbarElement;
    const query = target.value?.toLowerCase();
    if (!query) return;

    this.searchQuery.emit(query);
  }

  public handleClear(): void {
    this._searchValue = '';
    this.searchQuery.emit('');
  }
}
