import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe, UpperCasePipe } from '@angular/common';

import { ApplicationService } from '../../services/application.service';
import { ApplicationRecord } from '../../models/application';
import { ExperienceLabelPipe } from '../../pipes/experience-label.pipe';
@Component({
  selector: 'app-application-details',
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe, UpperCasePipe, ExperienceLabelPipe],
  templateUrl: './application-details.html',
  styleUrl: './application-details.css'
})
export class ApplicationDetails implements OnInit {
  application?: ApplicationRecord;

  constructor(
    private route: ActivatedRoute,
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.application = this.applicationService.getApplicationById(id);
  }
}