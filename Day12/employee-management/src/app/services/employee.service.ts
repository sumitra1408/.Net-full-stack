import { Injectable } from '@angular/core';
import { Employee, Task } from '../models/employee.model';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  private employees: Employee[] = [
    {
      id: 1,
      name: 'John',
      email: 'john@gmail.com',
      designation: 'Software Developer',
      department: 'IT'
    },
    {
      id: 2,
      name: 'Priya',
      email: 'priya@gmail.com',
      designation: 'UI Developer',
      department: 'Development'
    },
    {
      id: 3,
      name: 'Rahul',
      email: 'rahul@gmail.com',
      designation: 'Tester',
      department: 'Testing'
    },
    {
      id: 4,
      name: 'Sneha',
      email: 'sneha@gmail.com',
      designation: 'HR Executive',
      department: 'HR'
    },
    {
      id: 5,
      name: 'Arjun',
      email: 'arjun@gmail.com',
      designation: 'Backend Developer',
      department: 'IT'
    }
  ];

  private tasks: Task[] = [
    {
      id: 1,
      title: 'Complete Angular assignment',
      status: 'Completed'
    },
    {
      id: 2,
      title: 'Develop Login Page',
      status: 'In Progress'
    },
    {
      id: 3,
      title: 'Complete Employee Dashboard',
      status: 'Pending'
    }
  ];

  getEmployees(): Employee[] {
    return this.employees;
  }

  getTasks(): Task[] {
    return this.tasks;
  }
}