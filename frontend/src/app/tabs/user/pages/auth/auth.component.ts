import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IonContent } from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import {
  mailOutline,
  lockClosedOutline,
  logoGoogle,
  logoApple,
  eyeOffOutline,
  eyeOutline,
} from 'ionicons/icons';
import { AuthService } from 'src/shared/services/auth-service/auth.service';
import { LoginRegisterComponent } from '../../components/login-register/login-register.component';
import { UserStore } from '../../user.store';
import { Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { LOGIN_FORM_CONFIG, REGISTER_FORM_CONFIG } from 'src/app/app.settings';
import { Register } from 'src/shared/interfaces/auth.interfaces';

@Component({
  selector: 'app-auth',
  imports: [IonContent, LoginRegisterComponent, TranslatePipe],
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.scss'],
})
export class AuthComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly store = inject(UserStore);
  private readonly router = inject(Router);

  constructor() {
    addIcons({
      mailOutline,
      lockClosedOutline,
      logoGoogle,
      logoApple,
      eyeOffOutline,
      eyeOutline,
    });
  }

  public authForm: FormGroup = this.fb.group({
    username: [''],
    firstName: [''],
    lastName: [''],
    identifier: ['', [Validators.required]],
    email: [''],
    password: [
      '',
      [
        Validators.required,
        Validators.minLength(LOGIN_FORM_CONFIG.PASSWORD.MIN_CHARACTERS),
        Validators.maxLength(LOGIN_FORM_CONFIG.PASSWORD.MAX_CHARACTERS),
        Validators.pattern(LOGIN_FORM_CONFIG.PASSWORD.REGEX),
      ],
    ],
  });

  public isLoading = signal<boolean>(false);
  public isSuccessful = signal<boolean>(false);
  public hasUserInteracted = signal<boolean>(false);
  public applyShakeAnimation = signal<boolean>(false);
  public isSignUp = false;
  public hidePassword = true;

  public toggleSignUp(): void {
    this.isSignUp = !this.isSignUp;
    this.hasUserInteracted.set(true);

    const usernameControl = this.authForm.get('username');
    const firstNameControl = this.authForm.get('firstName');
    const lastNameControl = this.authForm.get('lastName');
    const emailControl = this.authForm.get('email');
    const identifierControl = this.authForm.get('identifier');
    if (this.isSignUp) {
      identifierControl?.clearValidators();
      identifierControl?.updateValueAndValidity();

      usernameControl?.setValidators([
        Validators.required,
        Validators.minLength(REGISTER_FORM_CONFIG.USERNAME.MIN_CHARACTERS),
        Validators.maxLength(REGISTER_FORM_CONFIG.USERNAME.MAX_CHARACTERS),
      ]);
      usernameControl?.markAsUntouched();
      usernameControl?.reset();
      usernameControl?.updateValueAndValidity();

      firstNameControl?.setValidators([
        Validators.required,
        Validators.minLength(REGISTER_FORM_CONFIG.FIRST_NAME.MIN_CHARACTERS),
        Validators.maxLength(REGISTER_FORM_CONFIG.FIRST_NAME.MAX_CHARACTERS),
      ]);
      firstNameControl?.markAsUntouched();
      firstNameControl?.reset();

      lastNameControl?.setValidators([
        Validators.required,
        Validators.minLength(REGISTER_FORM_CONFIG.LAST_NAME.MIN_CHARACTERS),
        Validators.maxLength(REGISTER_FORM_CONFIG.LAST_NAME.MAX_CHARACTERS),
      ]);
      lastNameControl?.markAsUntouched();
      lastNameControl?.reset();

      emailControl?.setValidators([
        Validators.required,
        Validators.email,
        Validators.minLength(REGISTER_FORM_CONFIG.EMAIL.MIN_CHARACTERS),
        Validators.maxLength(REGISTER_FORM_CONFIG.EMAIL.MAX_CHARACTERS),
      ]);
      emailControl?.markAsUntouched();
      emailControl?.reset();
    } else {
      setTimeout(() => {
        usernameControl?.clearValidators();
        usernameControl?.updateValueAndValidity();

        firstNameControl?.clearValidators();
        firstNameControl?.updateValueAndValidity();

        lastNameControl?.clearValidators();
        lastNameControl?.updateValueAndValidity();

        emailControl?.clearValidators();
        emailControl?.updateValueAndValidity();

        identifierControl?.setValidators([
          Validators.required,
          Validators.minLength(LOGIN_FORM_CONFIG.IDENTIFIER.MIN_CHARACTERS),
        ]);
        identifierControl?.updateValueAndValidity();
      }, 300);
    }
  }

  public onSubmit(value: {
    username: string;
    firstName: string;
    lastName: string;
    email: string;
    identifier: string;
    password: string;
  }): void {
    if (this.isSignUp) {
      this.doSignUp(
        value.username,
        value.firstName,
        value.lastName,
        value.email,
        value.password,
      );
    } else {
      this.doLogin(value.identifier, value.password);
    }
  }

  private doLogin(identifier: string, password: string) {
    if (this.isLoading()) return;

    this.isLoading.set(true);
    this.authService
      .login({
        identifier,
        password,
      })
      .then((response) => {
        if (!response) {
          this.applyShake();
          this.isLoading.set(false);
          return;
        }

        this.isSuccessful.set(true);
        this.store.setUserDetailsAndToken(response);
        this.authService.startTokenRefresh();

        setTimeout(() => {
          this.router.navigateByUrl('/user/profile');
          this.isSuccessful.set(false);
          this.authForm.reset();
          this.isLoading.set(false);
        }, 2000);
      })
      .catch(() => {
        this.applyShake();
        this.isLoading.set(false);
      });
  }

  private doSignUp(
    username: string,
    firstName: string,
    lastName: string,
    email: string,
    password: string,
  ) {
    this.isLoading.set(true);
    const register: Register = {
      username,
      firstName,
      lastName,
      email,
      password,
    };
    this.authService
      .register(register)
      .then((response) => {
        if (!response) return;

        this.isSuccessful.set(true);
        setTimeout(() => {
          this.isSuccessful.set(false);
          this.toggleSignUp();
          this.authForm.reset();
        }, 2000);
      })
      .catch(() => {
        this.applyShake();
      })
      .finally(() => this.isLoading.set(false));
  }

  private applyShake() {
    this.applyShakeAnimation.set(true);
    setTimeout(() => {
      this.applyShakeAnimation.set(false);
    }, 500);
  }
}
