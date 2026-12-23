import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface Student {
  id: number;
  name: string;
  department: string;
  email: string;
  year: string;
  phone: string;
}

@Component({
  selector: 'app-student-card',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './student-card.html',
  styleUrl: './student-card.css'
})
export class StudentCardComponent {
  @Input({ required: true }) student!: Student;
}