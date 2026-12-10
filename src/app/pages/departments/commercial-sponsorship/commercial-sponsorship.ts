
import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  selector: 'app-commercial-sponsorship',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './commercial-sponsorship.html',
  styleUrl: './commercial-sponsorship.css'
})
export class CommercialSponsorship {
  readonly submitted = signal(false);

  submitEnquiry(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    // Frontend demonstration until the backend enquiry API is connected.
    console.log('Commercial and Sponsorship enquiry:', form.value);

    this.submitted.set(true);
    form.resetForm();
  }
}
