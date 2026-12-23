import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { AuthService } from '../../services/auth.service';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.component.html',
  styleUrls: ['./employee-dashboard.component.css']
})
export class EmployeeDashboardComponent {

  user;
  tasks;

  constructor(
    private authService: AuthService,
    private employeeService: EmployeeService
  ) {
    this.user = this.authService.getCurrentUser();
    this.tasks = this.employeeService.getTasks();
  }

}