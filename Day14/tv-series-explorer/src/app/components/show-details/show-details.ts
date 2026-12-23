
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';

import { RatingStatusPipe } from '../../pipes/rating-status-pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { GenreFormatPipe } from '../../pipes/genre-format-pipe';
import { ShowStatusPipe } from '../../pipes/show-status-pipe';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShowStatusPipe
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetailsComponent implements OnInit {
  show: Show | null = null;
  loading = false;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage = 'Invalid show ID.';
      return;
    }

    this.loading = true;

    this.showService.getShowById(id).subscribe({
      next: (data: Show) => {
        this.show = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load show details.';
        this.loading = false;
      }
    });
  }
}
