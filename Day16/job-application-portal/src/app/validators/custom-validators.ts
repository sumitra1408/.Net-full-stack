import {
  AbstractControl,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';

// 1. Name Validator
export function nameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '');

    if (!value) return null;

    return /^[A-Za-z ]+$/.test(value) && value.trim().length > 0
      ? null
      : { invalidName: true };
  };
}

// 2. Email Domain Validator
export function emailDomainValidator(domains: string[]): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '');

    if (!value) return null;

    const domain = value.split('@')[1]?.toLowerCase();

    return domains.includes(domain)
      ? null
      : { invalidEmailDomain: true };
  };
}

// 3. Password Strength Validator
export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '');

    if (!value) return null;

    const errors: ValidationErrors = {};

    if (value.length < 6) errors['minPasswordLength'] = true;
    if (!/[A-Z]/.test(value)) errors['missingUppercase'] = true;
    if (!/[a-z]/.test(value)) errors['missingLowercase'] = true;
    if (!/[0-9]/.test(value)) errors['missingNumber'] = true;
    if (!/[^A-Za-z0-9\s]/.test(value)) errors['missingSpecialCharacter'] = true;
    if (/\s/.test(value)) errors['containsWhitespace'] = true;

    return Object.keys(errors).length ? errors : null;
  };
}

// 4. Password Match Validator
export function passwordMatchValidator(): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;

    if (!password || !confirmPassword) return null;

    return password === confirmPassword
      ? null
      : { passwordMismatch: true };
  };
}

// 5. Minimum Age Validator
export function minimumAgeValidator(minimumAge: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    if (!value) return null;

    const dob = new Date(value);
    const today = new Date();

    if (isNaN(dob.getTime()) || dob > today) {
      return { invalidDateOfBirth: true };
    }

    let age = today.getFullYear() - dob.getFullYear();

    const hasBirthdayPassed =
      today.getMonth() > dob.getMonth() ||
      (today.getMonth() === dob.getMonth() &&
       today.getDate() >= dob.getDate());

    if (!hasBirthdayPassed) age--;

    return age >= minimumAge ? null : { minimumAge: true };
  };
}

// 6. Username Validator
export function usernameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = String(control.value ?? '');

    if (!value) return null;

    return /^[A-Za-z][A-Za-z0-9_]*$/.test(value)
      ? null
      : { invalidUsername: true };
  };
}
export function uniqueSkillsValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const skills = control.value as { skillName: string }[];

    if (!Array.isArray(skills)) return null;

    const names = skills
      .map(skill => skill.skillName?.trim().toLowerCase())
      .filter(Boolean);

    return new Set(names).size === names.length
      ? null
      : { duplicateSkills: true };
  };
}