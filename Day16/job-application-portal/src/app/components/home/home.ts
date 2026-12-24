import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  title = 'Build Your Career With Us';
  description = 'Explore exciting career opportunities and submit your job application easily.';
  imageUrl = 'https://images.unsplash.com/photo-1521737711867-e3b97375f902?w=1000';
}