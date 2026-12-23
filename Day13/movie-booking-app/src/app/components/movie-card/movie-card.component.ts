
import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie.model';

import { MovieHighlightDirective } from '../../directives/movie-highlight.directive';
import { TrendingMovieDirective } from '../../directives/trending-movie.directive';

import { DiscountPipe } from '../../pipes/discount.pipe';
import { MovieDurationPipe } from '../../pipes/movie-duration.pipe';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlightDirective,
    TrendingMovieDirective,
    DiscountPipe,
    MovieDurationPipe
  ],
  templateUrl: './movie-card.component.html',
  styleUrls: ['./movie-card.component.css']
})
export class MovieCardComponent {

  @Input() movie!: Movie;

  showTimings: string[] = [
    '10:00 AM',
    '1:30 PM',
    '6:00 PM',
    '9:30 PM'
  ];

  bookTicket(): void {

    if (
      this.movie.availableSeats > 0 &&
      this.movie.status === 'Now Showing'
    ) {

      this.movie.availableSeats--;

      if (this.movie.availableSeats === 0) {
        this.movie.status = 'Housefull';
      }

      alert('Ticket booked successfully!');
    }
  }

  getRatingColor(): string {

    if (this.movie.rating >= 8) {
      return 'green';
    }
    else if (this.movie.rating >= 5) {
      return 'orange';
    }
    else {
      return 'red';
    }
  }

  getPriceColor(): string {
    return this.movie.discount > 0 ? 'green' : 'black';
  }

}
