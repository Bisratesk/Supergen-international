
import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  selector: 'app-club-services',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './club-services.html',
  styleUrl: './club-services.css'
})
export class ClubServices {
  readonly submitted = signal(false);

  submitEnquiry(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    // Frontend demonstration until the backend enquiry API is connected.
    console.log('Club Services enquiry:', form.value);

    this.submitted.set(true);
    form.resetForm();
  }
}
