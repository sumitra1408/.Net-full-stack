
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment.model';
import { AppointmentCardComponent } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [FormsModule, AppointmentCardComponent],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentListComponent {

  @Input() appointments: Appointment[] = [];

  @Output() cancellationRequested = new EventEmitter<number>();

  searchText = '';

  selectedDepartment = '';

  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  get filteredAppointments(): Appointment[] {

    return this.appointments.filter(appointment => {

      const matchesName = appointment.patientName
        .toLowerCase()
        .includes(this.searchText.toLowerCase());

      const matchesDepartment =
        this.selectedDepartment === '' ||
        appointment.department === this.selectedDepartment;

      return matchesName && matchesDepartment;

    });

  }

  cancelAppointment(id: number): void {
    this.cancellationRequested.emit(id);
  }

}
