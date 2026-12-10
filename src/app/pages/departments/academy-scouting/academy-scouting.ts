
import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface PlayerApplication {
  // Step 1: Player information
  fullName: string;
  dateOfBirth: string;
  gender: string;
  nationality: string;
  countryOfResidence: string;
  city: string;
  homeAddress: string;
  phoneNumber: string;
  emailAddress: string;

  // Step 2: Parent / guardian information
  guardianFullName: string;
  guardianRelationship: string;
  guardianPhoneNumber: string;
  guardianEmailAddress: string;
  emergencyContactNumber: string;
  guardianConsent: boolean;

  // Step 3: Football background and talent profile
  preferredPosition: string;
  secondaryPosition: string;
  preferredFoot: string;
  currentClub: string;
  previousClubs: string;
  yearsOfExperience: number | null;
  previousCompetitions: string;
  achievements: string;
  highlightVideoUrl: string;

  // Step 4: Physical information
  height: number | null;
  weight: number | null;
  fitnessLevel: string;
  existingInjuries: string;

  // Step 5: Consent
  informationAccuracy: boolean;
  academyRulesAgreement: boolean;
  contactPermission: boolean;
  photographyConsent: boolean;
  privacyPolicyAgreement: boolean;
}

@Component({
  selector: 'app-academy-scouting',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './academy-scouting.html',
  styleUrl: './academy-scouting.css'
})
export class AcademyScouting {
  currentStep = signal(1);
  submitted = signal(false);
  errorMessage = signal('');

  readonly totalSteps = 5;

  application: PlayerApplication = {
    fullName: '',
    dateOfBirth: '',
    gender: '',
    nationality: '',
    countryOfResidence: '',
    city: '',
    homeAddress: '',
    phoneNumber: '',
    emailAddress: '',

    guardianFullName: '',
    guardianRelationship: '',
    guardianPhoneNumber: '',
    guardianEmailAddress: '',
    emergencyContactNumber: '',
    guardianConsent: false,

    preferredPosition: '',
    secondaryPosition: '',
    preferredFoot: '',
    currentClub: '',
    previousClubs: '',
    yearsOfExperience: null,
    previousCompetitions: '',
    achievements: '',
    highlightVideoUrl: '',

    height: null,
    weight: null,
    fitnessLevel: '',
    existingInjuries: '',

    informationAccuracy: false,
    academyRulesAgreement: false,
    contactPermission: false,
    photographyConsent: false,
    privacyPolicyAgreement: false
  };

  selectedFiles: Record<string, File | null> = {
    profilePhoto: null,
    proofOfAge: null,
    identificationDocument: null,
    footballCV: null,
    certificates: null,
    recommendationLetter: null,
    medicalCertificate: null
  };

  // Scroll smoothly to the academy application form.
  scrollToApplication(): void {
    document.getElementById('academy-application')?.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }

  get isMinor(): boolean {
    if (!this.application.dateOfBirth) {
      return false;
    }

    const birthDate = new Date(this.application.dateOfBirth);
    const today = new Date();

    if (Number.isNaN(birthDate.getTime()) || birthDate > today) {
      return false;
    }

    let age = today.getFullYear() - birthDate.getFullYear();

    const birthdayHasNotOccurred =
      today.getMonth() < birthDate.getMonth() ||
      (today.getMonth() === birthDate.getMonth() &&
        today.getDate() < birthDate.getDate());

    if (birthdayHasNotOccurred) {
      age--;
    }

    return age < 18;
  }

  get progressPercentage(): number {
    return (this.currentStep() / this.totalSteps) * 100;
  }

  selectFile(event: Event, field: string): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;

    this.selectedFiles[field] = file;
  }

  nextStep(): void {
    this.errorMessage.set('');

    if (!this.validateCurrentStep()) {
      return;
    }

    let next = this.currentStep() + 1;

    // Adult applicants do not need to complete the guardian step.
    if (next === 2 && !this.isMinor) {
      next = 3;
    }

    this.currentStep.set(Math.min(next, this.totalSteps));
  }

  previousStep(): void {
    this.errorMessage.set('');

    let previous = this.currentStep() - 1;

    // Skip the guardian step when moving backwards for adult applicants.
    if (previous === 2 && !this.isMinor) {
      previous = 1;
    }

    this.currentStep.set(Math.max(previous, 1));
  }

  goToStep(step: number): void {
    if (step < 1 || step > this.totalSteps) {
      return;
    }

    if (step === 2 && !this.isMinor) {
      return;
    }

    if (step < this.currentStep()) {
      this.errorMessage.set('');
      this.currentStep.set(step);
    }
  }

  private validateCurrentStep(): boolean {
    const app = this.application;

    switch (this.currentStep()) {
      case 1:
        if (
          !app.fullName.trim() ||
          !app.dateOfBirth ||
          !app.gender ||
          !app.nationality.trim() ||
          !app.countryOfResidence.trim() ||
          !app.city.trim() ||
          !app.phoneNumber.trim() ||
          !app.emailAddress.trim()
        ) {
          return this.showError(
            'Please complete all required player information fields.'
          );
        }

        if (new Date(app.dateOfBirth) > new Date()) {
          return this.showError('Date of birth cannot be in the future.');
        }

        return true;

      case 2:
        if (!this.isMinor) {
          return true;
        }

        if (
          !app.guardianFullName.trim() ||
          !app.guardianRelationship ||
          !app.guardianPhoneNumber.trim() ||
          !app.emergencyContactNumber.trim() ||
          !app.guardianConsent
        ) {
          return this.showError(
            'Please complete the guardian information and provide guardian consent.'
          );
        }

        return true;

      case 3:
        if (
          !app.preferredPosition ||
          !app.preferredFoot ||
          app.yearsOfExperience === null ||
          app.yearsOfExperience < 0
        ) {
          return this.showError(
            'Please provide your preferred position, preferred foot, and years of experience.'
          );
        }

        if (
          app.highlightVideoUrl.trim() &&
          !this.isValidUrl(app.highlightVideoUrl)
        ) {
          return this.showError(
            'Please enter a valid link for your football highlight video.'
          );
        }

        return true;

      case 4:
        if (
          app.height === null ||
          app.height <= 0 ||
          app.weight === null ||
          app.weight <= 0 ||
          !app.fitnessLevel
        ) {
          return this.showError(
            'Please complete your height, weight, and fitness level.'
          );
        }

        return true;

      default:
        return true;
    }
  }

  submitApplication(): void {
    this.errorMessage.set('');

    if (
      !this.application.informationAccuracy ||
      !this.application.academyRulesAgreement ||
      !this.application.contactPermission ||
      !this.application.privacyPolicyAgreement
    ) {
      this.showError(
        'Please accept all required declarations and the privacy policy before submitting.'
      );
      return;
    }

    if (this.isMinor && !this.application.guardianConsent) {
      this.showError(
        'Parent or guardian consent is required for applicants under 18.'
      );
      return;
    }

    // Frontend demonstration only. The application is not stored on a server yet.
    console.log('Academy application:', this.application);
    console.log('Selected supporting files:', this.selectedFiles);

    this.submitted.set(true);
  }

  private showError(message: string): false {
    this.errorMessage.set(message);
    return false;
  }

  private isValidUrl(value: string): boolean {
    try {
      const url = new URL(value);
      return url.protocol === 'https:' || url.protocol === 'http:';
    } catch {
      return false;
    }
  }
}
