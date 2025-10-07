import { Component, effect, inject } from '@angular/core';
import { IonApp, IonRouterOutlet } from '@ionic/angular/standalone';
import { UserStore } from './tabs/user/user.store';
import { TranslateService } from '@ngx-translate/core';
import { LanguageEnum } from 'src/shared/interfaces/user.interfaces';
import { registerLocaleData } from '@angular/common';
import localeEs from '@angular/common/locales/es';
import localeIt from '@angular/common/locales/it';
import localeEn from '@angular/common/locales/en';

@Component({
  selector: 'app-root',
  imports: [IonApp, IonRouterOutlet],
  template: `
    <ion-app>
      <ion-router-outlet [mode]="'md'"></ion-router-outlet>
    </ion-app>
  `,
})
export class AppComponent {
  private readonly userStore = inject(UserStore);
  private readonly translate = inject(TranslateService);

  constructor() {
    effect(() => {
      registerLocaleData(localeEs, 'es');
      const languageEnum = this.userStore.languageSelected();
      const language = LanguageEnum[languageEnum];
      if (!language) return;

      this.translate.use(language);

      switch (languageEnum) {
        case LanguageEnum.ES_ES:
          registerLocaleData(localeEs);
          break;
        case LanguageEnum.IT_IT:
          registerLocaleData(localeIt);
          break;
        case LanguageEnum.EN_EN:
          registerLocaleData(localeEn);
          break;
      }
    });
  }
}
