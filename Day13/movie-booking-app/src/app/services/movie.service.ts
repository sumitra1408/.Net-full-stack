
import { Injectable } from '@angular/core';
import { Movie } from '../models/movie.model';

@Injectable({
  providedIn: 'root'
})
export class MovieService {

  private movies: Movie[] = [

    {
      id: 1,
      name: 'Pushpa 2: The Rule',
      poster: 'https://m.media-amazon.com/images/M/MV5BZjJmMjJmYWMtNTQyYy00NzcxLWE5N2EtMTY5NjRhMGZmYjNlXkEyXkFqcGc%40._V1_.jpg',
      language: 'Telugu',
      genre: 'Action',
      description: 'The continuation of Pushpa Raj story.',
      releaseDate: new Date('2024-12-05'),
      duration: 200,
      ticketPrice: 300,
      discount: 20,
      rating: 8.5,
      availableSeats: 20,
      status: 'Now Showing'
    },

    {
      id: 2,
      name: 'Kalki 2898 AD',
      poster: 'https://static.moviecrow.com/gallery/20240625/230568-Kalki%202898%20AD%20Prabhas%20Bhairava%20Bounty%20Hunter%20Super%20Hero%20Character.jpg',
      language: 'Telugu',
      genre: 'Sci-Fi',
      description: 'A futuristic science fiction adventure.',
      releaseDate: new Date('2024-06-27'),
      duration: 181,
      ticketPrice: 250,
      discount: 10,
      rating: 8.0,
      availableSeats: 15,
      status: 'Now Showing'
    },

    {
      id: 3,
      name: 'Devara',
      poster: 'https://cdn.gulte.com/wp-content/uploads/2023/05/Devara-First-Look-scaled.jpeg',
      language: 'Telugu',
      genre: 'Action',
      description: 'An action drama set near the sea.',
      releaseDate: new Date('2024-09-27'),
      duration: 175,
      ticketPrice: 280,
      discount: 15,
      rating: 7.8,
      availableSeats: 10,
      status: 'Now Showing'
    },

    {
      id: 4,
      name: 'Animal',
      poster: 'https://pbs.twimg.com/media/GDpJVGZbcAAHdfE.jpg',
      language: 'Hindi',
      genre: 'Drama',
      description: 'A family action drama.',
      releaseDate: new Date('2023-12-01'),
      duration: 201,
      ticketPrice: 200,
      discount: 5,
      rating: 7.0,
      availableSeats: 0,
      status: 'Housefull'
    },

    {
      id: 5,
      name: 'Leo',
      poster: 'https://img.mensxp.com/media/content/2023/Oct/image-1-credits--Sun-Pictures_651ebca31fb55.jpeg',
      language: 'Tamil',
      genre: 'Thriller',
      description: 'An action thriller about a mysterious man.',
      releaseDate: new Date('2023-10-19'),
      duration: 164,
      ticketPrice: 220,
      discount: 10,
      rating: 7.5,
      availableSeats: 0,
      status: 'Housefull'
    },

    {
      id: 6,
      name: 'Jawan',
      poster: 'https://cf-img-a-in.tosshub.com/sites/visualstory/wp/2023/08/F05liFBXoAQaSON.jpg?size=%2A%3A900',
      language: 'Hindi',
      genre: 'Action',
      description: 'An action-packed story about justice.',
      releaseDate: new Date('2023-09-07'),
      duration: 169,
      ticketPrice: 250,
      discount: 20,
      rating: 7.8,
      availableSeats: 25,
      status: 'Now Showing'
    },

    {
      id: 7,
      name: 'Game Changer',
      poster: 'https://pynr.in/wp-content/uploads/2025/01/Game-changer.jpg',
      language: 'Telugu',
      genre: 'Political Thriller',
      description: 'A political action thriller.',
      releaseDate: new Date('2025-01-10'),
      duration: 165,
      ticketPrice: 300,
      discount: 10,
      rating: 8.2,
      availableSeats: 30,
      status: 'Now Showing'
    },

    {
  id: 8,
  name: 'Arjun Reddy',
  poster: 'https://www.impawards.com/intl/india/2017/thumbs/imp_arjun_reddy.jpg',
  language: 'Telugu',
  genre: 'Romantic Drama',
  description: 'A passionate surgeon struggles with heartbreak and anger.',
  releaseDate: new Date('2017-08-25'),
  duration: 186,
  ticketPrice: 250,
  discount: 10,
  rating: 8.0,
  availableSeats: 25,
  status: 'Now Showing'
}
  ];

  getMovies(): Movie[] {
    return this.movies;
  }

}
