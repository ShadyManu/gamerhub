import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'decodeHtml',
  standalone: true,
})
export class DecodeHtmlPipe implements PipeTransform {
  transform(value: string): string {
    if (!value) return '';

    const txt = document.createElement('textarea');
    txt.innerHTML = value;
    const decoded = txt.value;

    return decoded.replace(/<\/?[^>]+(>|$)/g, '');
  }
}
