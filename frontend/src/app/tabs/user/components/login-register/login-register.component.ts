import {
  AfterViewInit,
  Component,
  effect,
  ElementRef,
  input,
  output,
  ViewChild,
} from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import {
  IonItem,
  IonIcon,
  IonInput,
  IonButton,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { REGISTER_FORM_CONFIG } from 'src/app/app.settings';
import { SpinnerComponent } from 'src/shared/components/spinner/spinner.component';
import { SuccessAnimationComponent } from 'src/shared/components/success-animation/success-animation.component';

@Component({
  selector: 'app-login-register',
  imports: [
    ReactiveFormsModule,
    IonButton,
    IonIcon,
    IonItem,
    IonInput,
    SpinnerComponent,
    SuccessAnimationComponent,
    TranslatePipe,
  ],
  templateUrl: './login-register.component.html',
  styleUrls: ['./login-register.component.scss'],
})
export class LoginRegisterComponent implements AfterViewInit {
  //#region Inputs
  public authForm = input.required<FormGroup>();
  public isSignUp = input.required<boolean>();
  public isLoading = input.required<boolean>();
  public isSuccessful = input.required<boolean>();
  public hasUserInteracted = input.required<boolean>();
  public applyShakeAnimation = input.required<boolean>();
  //#endregion

  @ViewChild('submitButton', { static: false })
  submitButton: ElementRef | null = null;

  public readonly minCharactersUsernam =
    REGISTER_FORM_CONFIG.USERNAME.MIN_CHARACTERS;
  public readonly maxCharactersUsername =
    REGISTER_FORM_CONFIG.USERNAME.MAX_CHARACTERS;
  public readonly minCharactersFirstName =
    REGISTER_FORM_CONFIG.FIRST_NAME.MIN_CHARACTERS;
  public readonly maxCharactersFirstName =
    REGISTER_FORM_CONFIG.FIRST_NAME.MAX_CHARACTERS;
  public readonly minCharactersLastName =
    REGISTER_FORM_CONFIG.LAST_NAME.MIN_CHARACTERS;
  public readonly maxCharactersLastName =
    REGISTER_FORM_CONFIG.LAST_NAME.MAX_CHARACTERS;

  public onSubmit = output<{
    username: string;
    firstName: string;
    lastName: string;
    email: string;
    identifier: string;
    password: string;
  }>();

  constructor() {
    effect(() => {
      if (this.isLoading() || this.isSuccessful()) {
        this.authForm().disable();
      } else {
        this.authForm().enable();
      }
    });
  }

  public ngAfterViewInit(): void {
    this.disableOrEnableSubmitButton();

    this.authForm().valueChanges.subscribe(() => {
      this.disableOrEnableSubmitButton();
    });
  }

  private disableOrEnableSubmitButton(): void {
    if (this.authForm().invalid) {
      (this.submitButton as any)?.el.setAttribute('disabled', 'true');
    } else {
      (this.submitButton as any)?.el?.removeAttribute('disabled');
    }
  }

  public onSubmitClick(): void {
    if (this.isLoading() || this.isSuccessful() || this.authForm().invalid)
      return;

    const username = this.authForm().get('username')?.value;
    const firstName = this.authForm().get('firstName')?.value;
    const lastName = this.authForm().get('lastName')?.value;
    const email = this.authForm().get('email')?.value;
    const identifier = this.authForm().get('identifier')?.value;
    const password = this.authForm().get('password')?.value;

    if (!password) return;

    this.onSubmit.emit({
      username,
      firstName,
      lastName,
      email,
      identifier,
      password,
    });
  }

  public removeSpaces(event: any): void {
    const inputValue = event.target.value;
    const valueWithoutSpaces = inputValue.replace(/\s/g, '');

    if (inputValue !== valueWithoutSpaces) {
      this.authForm().get('username')?.setValue(valueWithoutSpaces);
    }
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.values(formGroup.controls).forEach((control) => {
      control.markAsTouched();
      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      }
    });
  }
}
