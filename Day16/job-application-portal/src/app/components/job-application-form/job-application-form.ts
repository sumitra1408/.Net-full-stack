import { Component, OnInit } from '@angular/core';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { ApplicationService } from '../../services/application.service';

import {
  nameValidator,
  emailDomainValidator,
  passwordStrengthValidator,
  passwordMatchValidator,
  minimumAgeValidator,
  usernameValidator,
  uniqueSkillsValidator
} from '../../validators/custom-validators';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './job-application-form.html',
  styleUrl: './job-application-form.css'
})
export class JobApplicationForm implements OnInit {
  applicationForm: FormGroup;
  successMessage = '';

  qualifications = [
    'B.Tech', 'B.E', 'B.Sc', 'BCA', 'MCA', 'M.Tech', 'MBA'
  ];

  jobRoles = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService,
    private router: Router
  ) {
    this.applicationForm = this.fb.group({
      personalInformation: this.fb.group({
        fullName: ['', [
            Validators.required,
            Validators.minLength(3),
            Validators.maxLength(60),
            nameValidator()
          ]],
        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])
        ]],
        phone: ['', [
  Validators.required,
  Validators.minLength(10),
  Validators.maxLength(10),
  Validators.pattern(/^[0-9]{10}$/)
]],
        dateOfBirth: ['', [Validators.required, minimumAgeValidator(18)]],
        gender: ['', Validators.required],
        address: ['', [Validators.required, Validators.minLength(10)]],
        city: ['', Validators.required],
        pinCode: ['', [
  Validators.required,
  Validators.minLength(6),
  Validators.maxLength(6),
  Validators.pattern(/^[0-9]{6}$/)
]],
      }),

      educationalInformation: this.fb.group({
        qualification: ['', Validators.required],
        specialization: ['', Validators.required],
        collegeName: ['', Validators.required],
        graduationYear: ['', [
          Validators.required,
          Validators.min(1950),
          Validators.max(new Date().getFullYear())
        ]],
        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]
      }),

      professionalInformation: this.fb.group({
        jobRole: ['', Validators.required],
        experienceType: ['Fresher', Validators.required],
        yearsOfExperience: [null],
        previousCompany: [''],
        expectedSalary: ['', [Validators.required, Validators.min(15000)]],
        preferredLocation: ['', Validators.required],
        noticePeriod: ['']
      }),

      skills: this.fb.array(
        [this.createSkill()],
        [Validators.minLength(1), uniqueSkillsValidator()]
      ),

      projects: this.fb.array([]),

      accountInformation: this.fb.group({
        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator()
        ]],
        password: ['', [
          Validators.required,
          passwordStrengthValidator()
        ]],
        confirmPassword: ['', Validators.required],
        terms: [false, Validators.requiredTrue]
      }, {
        validators: passwordMatchValidator()
      })
    });
  }

  ngOnInit(): void {
    this.applicationForm
      .get('professionalInformation.experienceType')
      ?.valueChanges.subscribe(type => {
        this.updateExperienceValidators(type);
      });
  }

  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  createSkill(): FormGroup {
    return this.fb.group({
      skillName: ['', Validators.required],
      proficiency: ['Beginner', Validators.required]
    });
  }

  createProject(): FormGroup {
    return this.fb.group({
      projectTitle: ['', Validators.required],
      technologiesUsed: ['', Validators.required],
      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],
      githubUrl: ['', Validators.pattern(/^https?:\/\/.+/)]
    });
  }

  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }
  }

  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
    }
  }

  addProject(): void {
    this.projects.push(this.createProject());
  }

  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  updateExperienceValidators(type: string): void {
    const group = this.applicationForm.get('professionalInformation');

    const years = group?.get('yearsOfExperience');
    const company = group?.get('previousCompany');
    const notice = group?.get('noticePeriod');

    if (type === 'Experienced') {
      years?.setValidators([Validators.required, Validators.min(0.1)]);
      company?.setValidators([Validators.required]);
      notice?.setValidators([Validators.required]);
    } else {
      years?.clearValidators();
      company?.clearValidators();
      notice?.clearValidators();

      years?.setValue(null);
      company?.setValue('');
      notice?.setValue('');
    }

    years?.updateValueAndValidity();
    company?.updateValueAndValidity();
    notice?.updateValueAndValidity();
  }

  isInvalid(path: string): boolean {
    const control = this.applicationForm.get(path);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  // Populate the complete form using setValue()
  fillSample(): void {
    this.applicationForm.setValue({
      personalInformation: {
        fullName: 'Sumitra Somepally',
        email: 'applicant@gmail.com',
        phone: '9876543210',
        dateOfBirth: '2000-05-10',
        gender: 'Female',
        address: 'Gudlavalleru Engineering College',
        city: 'Narasaraopet',
        pinCode: '522601'
      },
      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Computer Science',
        collegeName: 'Gudlavalleru Engineering College',
        graduationYear: new Date().getFullYear(),
        percentage: 85
      },
      professionalInformation: {
        jobRole: 'Frontend Developer',
        experienceType: 'Fresher',
        yearsOfExperience: null,
        previousCompany: '',
        expectedSalary: 25000,
        preferredLocation: 'Hyderabad',
        noticePeriod: ''
      },
      skills: [
        { skillName: 'HTML', proficiency: 'Advanced' }
      ],
      projects: [],
      accountInformation: {
        username: 'developer01',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        terms: true
      }
    });

    this.updateExperienceValidators('Fresher');
  }

  // Update selected fields using patchValue()
  updateSampleName(): void {
    this.applicationForm.patchValue({
      personalInformation: {
        fullName: 'Sample Applicant'
      }
    });
  }

  resetForm(): void {
    this.applicationForm.reset();

    this.applicationForm.patchValue({
      professionalInformation: {
        experienceType: 'Fresher'
      }
    });

    this.skills.clear();
    this.skills.push(this.createSkill());
    this.projects.clear();

    this.updateExperienceValidators('Fresher');
    this.successMessage = '';
  }

  submitApplication(): void {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const formValue = this.applicationForm.getRawValue();

    const {
      accountInformation,
      ...applicationData
    } = formValue;

    // Password and confirmPassword are deliberately excluded.
    this.applicationService.addApplication(applicationData);

    this.successMessage = 'Application submitted successfully!';

    alert(this.successMessage);

    this.resetForm();
    this.router.navigate(['/applications']);
  }
}