import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MovieService } from '../../services/movie.service';
import { Movie } from '../../models/movie.model';
import { MovieCardComponent } from '../movie-card/movie-card.component';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MovieCardComponent
  ],
  templateUrl: './movies.component.html',
  styleUrls: ['./movies.component.css']
})
export class MoviesComponent {

  movies: Movie[] = [];

  selectedLanguage: string = 'All';
  selectedStatus: string = 'All';

  languages: string[] = [
    'Telugu',
    'Hindi',
    'Tamil'
  ];

  constructor(private movieService: MovieService) {
    this.movies = this.movieService.getMovies();
  }

  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;

    });

  }

  get selectedMovie(): Movie | null {

    return this.filteredMovies.length > 0
      ? this.filteredMovies[0]
      : null;

  }

}