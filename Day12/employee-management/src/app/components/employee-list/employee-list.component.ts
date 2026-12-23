import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Employee } from '../../models/employee.model';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.component.html',
  styleUrls: ['./employee-list.component.css']
})
export class EmployeeListComponent {

  @Input() employees: Employee[] = [];

}