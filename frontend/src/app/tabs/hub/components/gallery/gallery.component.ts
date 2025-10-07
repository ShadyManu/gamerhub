import {
  Component,
  inject,
  CUSTOM_ELEMENTS_SCHEMA,
  output,
} from '@angular/core';
import { HubStore } from '../../hub.store';
import { SessionFileResource } from 'src/shared/interfaces/session.interfaces';

// import function to register Swiper custom elements
import { register } from 'swiper/element/bundle';
// register Swiper custom elements
register();

@Component({
  selector: 'app-gallery',
  imports: [],
  templateUrl: './gallery.component.html',
  styleUrls: ['./gallery.component.scss'],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class GalleryComponent {
  public selectedFile = output<SessionFileResource>();

  public readonly hubStore = inject(HubStore);
}
