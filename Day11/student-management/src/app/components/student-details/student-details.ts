import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Student } from '../student-card/student-card';

@Component({
  selector: 'app-student-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class StudentDetailsComponent implements OnInit {

  student: Student | undefined;

  private students: Student[] = [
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

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.student = this.students.find(
      student => student.id === id
    );
  }
}