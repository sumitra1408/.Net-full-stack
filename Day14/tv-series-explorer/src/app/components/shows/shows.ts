
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';
import { ShowCardComponent } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, FormsModule, ShowCardComponent],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class ShowsComponent implements OnInit {
  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';
  selectedGenre = '';
  selectedLanguage = '';
  selectedStatus = '';
  minimumRating = 0;

  loading = false;
  errorMessage = '';

  constructor(private showService: ShowService) {}

  ngOnInit(): void {
    this.loading = true;

    this.showService.getAllShows().subscribe({
      next: (data: Show[]) => {
        this.shows = data;
        this.applyFilters();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load shows. Please try again.';
        this.loading = false;
      }
    });
  }

  get genres(): string[] {
    return [...new Set(this.shows.flatMap(show => show.genres || []))].sort();
  }

  get languages(): string[] {
    return [...new Set(
      this.shows.map(show => show.language).filter(
        (language): language is string => !!language
      )
    )].sort();
  }

  applyFilters(): void {
    const search = this.searchText.toLowerCase().trim();

    this.filteredShows = this.shows.filter(show => {
      const matchesName = show.name.toLowerCase().includes(search);
      const matchesGenre = !this.selectedGenre ||
        show.genres.includes(this.selectedGenre);
      const matchesLanguage = !this.selectedLanguage ||
        show.language === this.selectedLanguage;
      const matchesStatus = !this.selectedStatus ||
        show.status === this.selectedStatus;
      const matchesRating = (show.rating?.average ?? 0) >= this.minimumRating;

      return matchesName && matchesGenre &&
        matchesLanguage && matchesStatus && matchesRating;
    });
  }

  resetFilters(): void {
    this.searchText = '';
    this.selectedGenre = '';
    this.selectedLanguage = '';
    this.selectedStatus = '';
    this.minimumRating = 0;
    this.applyFilters();
  }
}
