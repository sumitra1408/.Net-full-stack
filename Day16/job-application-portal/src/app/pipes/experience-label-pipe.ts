import { Pipe, PipeTransform } from '@angular/core';


@Pipe({
  name: 'experienceLabel',
  standalone: true
})
export class ExperienceLabelPipe implements PipeTransform {
  transform(value: string): string {
    return value === 'Fresher'
      ? 'Entry-Level Candidate'
      : 'Experienced Candidate';
  }
}