
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/episode';

import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class EpisodesComponent implements OnInit {
  episodes: Episode[] = [];
  loading = false;
  errorMessage = '';
  showId = 0;

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(this.showId) || this.showId <= 0) {
      this.errorMessage = 'Invalid show ID.';
      return;
    }

    this.loading = true;

    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data: Episode[]) => {
        this.episodes = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load episodes.';
        this.loading = false;
      }
    });
  }
}
