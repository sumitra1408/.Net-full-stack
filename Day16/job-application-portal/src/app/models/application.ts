export interface ApplicationRecord {
  id: number;
  personalInformation: {
    fullName: string;
    email: string;
    phone: string;
    dateOfBirth: string;
    gender: string;
    address: string;
    city: string;
    pinCode: string;
  };
  educationalInformation: {
    qualification: string;
    specialization: string;
    collegeName: string;
    graduationYear: number;
    percentage: number;
  };
  professionalInformation: {
    jobRole: string;
    experienceType: string;
    yearsOfExperience: number | null;
    previousCompany: string;
    expectedSalary: number;
    preferredLocation: string;
    noticePeriod: string;
  };
  skills: {
    skillName: string;
    proficiency: string;
  }[];
  projects: {
    projectTitle: string;
    technologiesUsed: string;
    projectDescription: string;
    githubUrl: string;
  }[];
}