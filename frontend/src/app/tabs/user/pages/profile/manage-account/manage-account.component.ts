import { AuthService } from 'src/shared/services/auth-service/auth.service';
import { Component, inject, signal } from '@angular/core';
import {
  IonRouterOutlet,
  IonContent,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonList,
  IonItem,
  IonLabel,
  IonInput,
  IonButton,
  NavController,
} from '@ionic/angular/standalone';
import { UserStore } from '../../../user.store';
import { TranslatePipe } from '@ngx-translate/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MANAGE_ACCOUNT_FORM_CONFIG } from 'src/app/app.settings';
import { confirmPasswordValidator } from 'src/shared/validators/password-match.validator';
import { LanguageEnum } from 'src/shared/interfaces/user.interfaces';
import { UpdateUser } from 'src/shared/interfaces/auth.interfaces';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';

@Component({
  selector: 'app-manage-account',
  imports: [
    IonButton,
    IonInput,
    IonLabel,
    IonItem,
    IonList,
    IonCardContent,
    IonCardTitle,
    IonCardHeader,
    IonCard,
    IonContent,
    TranslatePipe,
    ReactiveFormsModule,
    SpinnerComponent,
  ],
  templateUrl: './manage-account.component.html',
  styleUrls: ['./manage-account.component.scss'],
})
export class ManageAccountComponent {
  private readonly ionicRouter = inject(IonRouterOutlet);
  public readonly navCtrl = inject(NavController);
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  public readonly userStore = inject(UserStore);

  public readonly manageAccountForm = this.fb.group({
    firstName: [
      this.userStore.firstName(),
      [
        Validators.required,
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.FIRST_NAME.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.FIRST_NAME.MAX_CHARACTERS,
        ),
      ],
    ],
    lastName: [
      this.userStore.lastName(),
      [
        Validators.required,
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.LAST_NAME.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.LAST_NAME.MAX_CHARACTERS,
        ),
      ],
    ],
    username: [
      this.userStore.username(),
      [
        Validators.required,
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.USERNAME.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.USERNAME.MAX_CHARACTERS,
        ),
      ],
    ],
    oldPassword: [
      '',
      [
        Validators.required,
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MAX_CHARACTERS,
        ),
        Validators.pattern(MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.REGEX),
      ],
    ],
    newPassword: [
      null,
      [
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MAX_CHARACTERS,
        ),
        Validators.pattern(MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.REGEX),
      ],
    ],
    confirmPassword: [
      null,
      [
        Validators.minLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MIN_CHARACTERS,
        ),
        Validators.maxLength(
          MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.MAX_CHARACTERS,
        ),
        Validators.pattern(MANAGE_ACCOUNT_FORM_CONFIG.PASSWORD.REGEX),
        confirmPasswordValidator,
      ],
    ],
    language: [this.userStore.languageSelected(), [Validators.required]],
  });

  public flags: FlagIcon[] = [
    {
      key: 'it-flag',
      value: LanguageEnum.IT_IT,
      src: 'assets/icons/flags/it-it.svg',
    },
    {
      key: 'es-flag',
      value: LanguageEnum.ES_ES,
      src: 'assets/icons/flags/es-es.svg',
    },
    {
      key: 'en-flag',
      value: LanguageEnum.EN_EN,
      src: 'assets/icons/flags/en-en.svg',
    },
  ];
  public readonly selectedFlag = signal<LanguageEnum>(
    this.userStore.languageSelected(),
  );
  public readonly hasUpdated = signal<boolean>(false);
  public readonly isUpdating = signal<boolean>(false);
  public readonly isDeleting = signal<boolean>(false);

  public changeLanguage(language: LanguageEnum): void {
    if (this.isUpdating() || this.hasUpdated()) return;
    this.selectedFlag.set(language);
    this.manageAccountForm.get('language')?.setValue(language);
  }

  public onSubmit(): void {
    if (this.hasUpdated() || this.isUpdating()) return;

    const newFirstName = this.manageAccountForm.get('firstName')?.value;
    if (!newFirstName) return;
    const newLastName = this.manageAccountForm.get('lastName')?.value;
    if (!newLastName) return;
    const newUsername = this.manageAccountForm.get('username')?.value;
    if (!newUsername) return;
    const oldPassword = this.manageAccountForm.get('oldPassword')?.value;
    if (!oldPassword) return;

    const newPassword = this.manageAccountForm.get('newPassword')?.value ?? '';
    const confirmPassword =
      this.manageAccountForm.get('confirmPassword')?.value ?? '';

    const language = this.manageAccountForm.get('language')?.value;
    if (language === null || language === undefined) return;

    this.isUpdating.set(true);

    const updateUser: UpdateUser = {
      newFirstName,
      newLastName,
      newUsername,
      oldPassword,
      newPassword,
      confirmPassword,
      language,
    };

    this.authService
      .updateUser(updateUser)
      .then(async (response) => {
        if (!response) return;

        this.userStore.updateUser(updateUser);
        this.manageAccountForm.disable();
        const refresh = await this.authService.refresh();
        if (refresh) {
          this.userStore.setRefreshToken(
            refresh.accessToken,
            refresh.refreshToken,
            refresh.expiresIn,
          );
        }
        this.hasUpdated.set(true);

        setTimeout(() => {
          this.navCtrl.navigateBack('/user/profile');
        }, 300);
      })
      .finally(() => this.isUpdating.set(false));
  }

  public onDeleteProfile() {
    const oldPassword = this.manageAccountForm.get('oldPassword')?.value;
    if (!oldPassword) return;

    this.isDeleting.set(true);
    this.authService
      .deleteUser({ password: oldPassword })
      .then((response) => {
        if (!response) return;
        this.userStore.logout();
        this.authService.logout();
      })
      .finally(() => {
        this.isDeleting.set(false);
      });
  }

  public ionViewDidEnter(): void {
    this.ionicRouter.swipeGesture = true;
  }
  public ionViewDidLeave(): void {
    this.ionicRouter.swipeGesture = false;
  }
}

interface FlagIcon {
  key: string;
  value: LanguageEnum;
  src: string;
}
