import { Routes } from '@angular/router';

import { HomeComponent } from './components/home/home';
import { AboutComponent } from './components/about/about';
import { StudentsComponent } from './components/students/students';
import { StudentDetailsComponent } from './components/student-details/student-details';

export const routes: Routes = [

  // Default route
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  // Static routes
  {
    path: 'home',
    component: HomeComponent
  },
  {
    path: 'about',
    component: AboutComponent
  },

  // Parent route with child routes
  {
    path: 'students',
    component: StudentsComponent,
    children: [
      {
        path: ':id',
        component: StudentDetailsComponent
      }
    ]
  },

  // Wildcard route
  {
    path: '**',
    redirectTo: 'home'
  }
];