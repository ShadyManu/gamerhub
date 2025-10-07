import {
  Component,
  ElementRef,
  inject,
  signal,
  ViewChild,
} from '@angular/core';
import {
  IonContent,
  IonIcon,
  IonList,
  IonItem,
  IonLabel,
  IonImg,
  IonRouterOutlet,
  IonRippleEffect,
  IonProgressBar,
} from '@ionic/angular/standalone';
import { TranslatePipe } from '@ngx-translate/core';
import { addIcons } from 'ionicons';
import {
  cloudUploadOutline,
  globe,
  helpCircle,
  logOut,
  pencil,
  person,
  shield,
} from 'ionicons/icons';
import { UserStore } from '../../user.store';
import { AuthService } from 'src/shared/services/auth-service/auth.service';
import { Router } from '@angular/router';
import { MAX_PICTURE_SIZE, VALID_IMAGE_TYPES } from 'src/app/app.settings';

@Component({
  selector: 'app-profile',
  imports: [
    IonProgressBar,
    IonImg,
    IonLabel,
    IonItem,
    IonList,
    IonIcon,
    IonContent,
    TranslatePipe,
    IonRippleEffect,
  ],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss'],
})
export class ProfileComponent {
  @ViewChild('fileInput') fileInput!: ElementRef;

  public readonly store = inject(UserStore);
  public readonly router = inject(Router);
  private readonly ionicRouter = inject(IonRouterOutlet);
  private readonly authService = inject(AuthService);

  public readonly isPictureLoading = signal(false);

  constructor() {
    addIcons({
      pencil,
      person,
      globe,
      helpCircle,
      shield,
      logOut,
      cloudUploadOutline,
    });

    this.ionicRouter.swipeGesture = false;
  }

  public triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
  public onFileSelected(event: any) {
    const file = event.target.files[0];
    if (
      !file ||
      !VALID_IMAGE_TYPES.includes(file.type) ||
      file.size > MAX_PICTURE_SIZE
    ) {
      return;
    }

    this.uploadProfilePicture(file);
  }
  private uploadProfilePicture(file: File) {
    const validImageTypes = ['image/jpeg', 'image/png', 'image/gif'];
    if (!file || !validImageTypes.includes(file.type)) {
      return;
    }

    this.isPictureLoading.set(true);
    const formData = new FormData();
    formData.append('file', file, file.name);

    this.authService
      .updateProfilePicture(formData)
      .then((imageUrl) => {
        if (!imageUrl) return;

        this.store.updateProfilePicture(imageUrl);
      })
      .catch((err) => console.error('Errore nel caricamento:', err));
  }

  public async logout() {
    await this.authService.logout();
  }
}
