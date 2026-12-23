
export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  status: string;
  runtime: number | null;
  premiered: string | null;
  officialSite: string | null;
  summary: string | null;

  image: {
    medium: string;
    original: string;
  } | null;

  rating: {
    average: number | null;
  } | null;
}

export interface ShowSearchResult {
  score: number;
  show: Show;
}
