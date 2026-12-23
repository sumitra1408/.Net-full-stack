
import { Component, ViewChild } from '@angular/core';

import { Appointment } from '../../models/appointment.model';

import { AppointmentFormComponent } from '../appointment-form/appointment-form';
import { AppointmentListComponent } from '../appointment-list/appointment-list';
import { AppointmentSummaryComponent } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    AppointmentFormComponent,
    AppointmentListComponent,
    AppointmentSummaryComponent
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class AppointmentsComponent {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentFormComponent)
  appointmentForm!: AppointmentFormComponent;

  addAppointment(appointment: Appointment): void {

    this.appointments = [
      ...this.appointments,
      appointment
    ];

    alert('Appointment booked successfully!');

  }

  cancelAppointment(id: number): void {

    this.appointments = this.appointments.map(appointment => {

      if (appointment.id === id) {
        return {
          ...appointment,
          status: 'Cancelled'
        };
      }

      return appointment;

    });

  }

  clearForm(): void {
    this.appointmentForm.resetAppointmentForm();
  }

  focusPatientName(): void {
    this.appointmentForm.focusPatientName();
  }

}
