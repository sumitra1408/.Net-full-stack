import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import {
  Student,
  StudentCardComponent
} from '../student-card/student-card';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [StudentCardComponent, RouterOutlet],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class StudentsComponent {

  students: Student[] = [
    {
      id: 1,
      name: 'Sumitra Somepally',
      department: 'Information Technology',
      email: 'sumitra@example.com',
      year: '4th Year',
      phone: '9876543210'
    },
    {
      id: 2,
      name: 'Akhil Kumar',
      department: 'Computer Science',
      email: 'akhil@example.com',
      year: '3rd Year',
      phone: '9876543211'
    },
    {
      id: 3,
      name: 'Priya Sharma',
      department: 'Electronics',
      email: 'priya@example.com',
      year: '2nd Year',
      phone: '9876543212'
    },
    {
      id: 4,
      name: 'Rahul Reddy',
      department: 'Mechanical',
      email: 'rahul@example.com',
      year: '4th Year',
      phone: '9876543213'
    },
    {
      id: 5,
      name: 'Sneha Devi',
      department: 'Information Technology',
      email: 'sneha@example.com',
      year: '3rd Year',
      phone: '9876543214'
    },
    {
      id: 6,
      name: 'Kiran Kumar',
      department: 'Civil Engineering',
      email: 'kiran@example.com',
      year: '2nd Year',
      phone: '9876543215'
    }
  ];
}