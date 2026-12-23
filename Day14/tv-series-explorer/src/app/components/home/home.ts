
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show';
import { ShowCardComponent } from '../show-card/show-card';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, ShowCardComponent],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class HomeComponent implements OnInit {
  featuredShows: Show[] = [];
  loading = false;
  errorMessage = '';

  constructor(private showService: ShowService) {}

  ngOnInit(): void {
    this.loading = true;

    this.showService.getAllShows().subscribe({
      next: (data: Show[]) => {
        this.featuredShows = data.slice(0, 8);
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load featured shows.';
        this.loading = false;
      }
    });
  }
}
