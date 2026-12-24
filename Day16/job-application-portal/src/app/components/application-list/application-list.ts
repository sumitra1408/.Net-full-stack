import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApplicationService } from '../../services/application.service';
import { ApplicationRecord } from '../../models/application';

@Component({
  selector: 'app-application-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './application-list.html',
  styleUrl: './application-list.css'
})
export class ApplicationList implements OnInit {
  applications: ApplicationRecord[] = [];
  searchText = '';
  selectedRole = '';

  constructor(private applicationService: ApplicationService) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  get filteredApplications(): ApplicationRecord[] {
    return this.applications.filter(app => {
      const name = app.personalInformation.fullName.toLowerCase();

      const matchesName = name.includes(this.searchText.toLowerCase());
      const matchesRole =
        !this.selectedRole ||
        app.professionalInformation.jobRole === this.selectedRole;

      return matchesName && matchesRole;
    });
  }

  deleteApplication(id: number): void {
    if (confirm('Are you sure you want to delete this application?')) {
      this.applicationService.deleteApplication(id);
      this.loadApplications();
    }
  }
}