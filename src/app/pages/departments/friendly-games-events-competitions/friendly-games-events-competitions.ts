
import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  selector: 'app-friendly-games-events-competitions',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './friendly-games-events-competitions.html',
  styleUrl: './friendly-games-events-competitions.css'
})
export class FriendlyGamesEventsCompetitions {
  readonly submitted = signal(false);

  submitEnquiry(form: NgForm): void {
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    // This is a frontend demonstration until an enquiry API is connected.
    console.log('Event enquiry:', form.value);
    this.submitted.set(true);
    form.resetForm();
  }
}
