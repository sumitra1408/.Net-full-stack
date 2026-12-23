
import {
  Component,
  Output,
  EventEmitter,
  ViewChild,
  ElementRef
} from '@angular/core';

import { FormsModule, NgForm } from '@angular/forms';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentFormComponent {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentForm') appointmentForm!: NgForm;

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  patient = {
    patientName: '',
    email: '',
    phone: '',
    age: null as number | null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: ''
  };

  termsAccepted = false;

  minDate = this.getTodayDate();

  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctors: { [key: string]: string[] } = {
    'General Medicine': [
      'Dr. Ravi Kumar',
      'Dr. Priya Sharma'
    ],

    'Cardiology': [
      'Dr. Arjun Reddy',
      'Dr. Sneha Rao'
    ],

    'Dermatology': [
      'Dr. Meera Patel',
      'Dr. Kiran Kumar'
    ],

    'Orthopedics': [
      'Dr. Suresh Babu',
      'Dr. Anjali Verma'
    ],

    'Neurology': [
      'Dr. Rahul Singh',
      'Dr. Divya Reddy'
    ]
  };

  get availableDoctors(): string[] {
    return this.doctors[this.patient.department] || [];
  }

  getTodayDate(): string {
    const today = new Date();

    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  onDepartmentChange(): void {
    this.patient.doctorName = '';
  }

  submitAppointment(): void {

    if (!this.appointmentForm.valid || !this.termsAccepted) {
      return;
    }

    const newAppointment: Appointment = {
      id: Date.now(),
      patientName: this.patient.patientName,
      email: this.patient.email,
      phone: this.patient.phone,
      age: this.patient.age!,
      gender: this.patient.gender,
      department: this.patient.department,
      doctorName: this.patient.doctorName,
      appointmentDate: this.patient.appointmentDate,
      appointmentTime: this.patient.appointmentTime,
      reason: this.patient.reason,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(newAppointment);

    this.resetAppointmentForm();
  }

  resetAppointmentForm(): void {

    this.patient = {
      patientName: '',
      email: '',
      phone: '',
      age: null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: ''
    };

    this.termsAccepted = false;

    if (this.appointmentForm) {
      this.appointmentForm.resetForm(this.patient);
    }
  }

  focusPatientName(): void {
    this.patientNameInput.nativeElement.focus();
  }

}
