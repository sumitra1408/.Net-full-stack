import {
  Directive,
  ElementRef,
  Input,
  OnChanges,
  Renderer2,
  SimpleChanges
} from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovieDirective implements OnChanges {

  @Input() appTrendingMovie: number = 0;

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}

  ngOnChanges(changes: SimpleChanges): void {

    if (this.appTrendingMovie >= 8.5) {

      this.renderer.setStyle(
        this.element.nativeElement,
        'border',
        '3px solid gold'
      );

    } else {

      this.renderer.removeStyle(
        this.element.nativeElement,
        'border'
      );

    }
  }
}