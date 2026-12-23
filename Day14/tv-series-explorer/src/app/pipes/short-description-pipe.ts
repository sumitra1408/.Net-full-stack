
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {
  transform(value: string | null | undefined, limit = 120): string {
    if (!value) return 'No description available.';

    const plainText = value.replace(/<[^>]*>/g, '').trim();

    if (plainText.length <= limit) return plainText;

    return plainText.substring(0, limit).trim() + '...';
  }
}
