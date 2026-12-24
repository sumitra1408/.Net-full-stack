import { Injectable } from '@angular/core';
import { ApplicationRecord } from '../models/application';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: ApplicationRecord[] = [];
  private nextId = 1;

  addApplication(application: Omit<ApplicationRecord, 'id'>): void {
    this.applications.push({
      ...application,
      id: this.nextId++
    });
  }

  getAllApplications(): ApplicationRecord[] {
    return [...this.applications];
  }

  getApplicationById(id: number): ApplicationRecord | undefined {
    return this.applications.find(app => app.id === id);
  }

  deleteApplication(id: number): void {
    this.applications = this.applications.filter(app => app.id !== id);
  }
}