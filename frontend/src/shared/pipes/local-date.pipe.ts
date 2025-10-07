import { inject, Pipe, PipeTransform } from '@angular/core';
import { formatDate } from '@angular/common';
import { UserStore } from 'src/app/tabs/user/user.store';

@Pipe({
  name: 'localDate',
})
export class LocalDatePipe implements PipeTransform {
  private readonly language = inject(UserStore).language();

  transform(value: any, format: string) {
    if (!value) {
      return '';
    }
    if (!format) {
      format = 'shortDate';
    }

    return formatDate(value, format, this.language);
  }
}
