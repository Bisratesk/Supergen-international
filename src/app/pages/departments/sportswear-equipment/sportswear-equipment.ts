
import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterLink } from '@angular/router';

interface SampleProduct {
  name: string;
  description: string;
  image: string;
}

@Component({
  selector: 'app-sportswear-equipment',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './sportswear-equipment.html',
  styleUrl: './sportswear-equipment.css'
})
export class SportswearEquipment {

  readonly selectedProduct = signal('');
  readonly selectedItem = signal<SampleProduct | null>(null);
  readonly submitted = signal(false);
  readonly showEnquiryModal = signal(false);

  readonly currentStep = signal(1);

  readonly products: Record<string, SampleProduct[]> = {
    'Home Kits': [
      {
        name: 'Classic Home Kit',
        description: 'Traditional home jersey and matching shorts.',
        image: 'https://placehold.co/400x500/16834a/ffffff?text=Classic+Home+Kit'
      },
      {
        name: 'Modern Home Kit',
        description: 'Modern football jersey with a stylish design.',
        image: 'https://placehold.co/400x500/123b24/ffffff?text=Modern+Home+Kit'
      },
      {
        name: 'Premium Home Kit',
        description: 'Premium-quality home jersey and shorts.',
        image: 'https://placehold.co/400x500/226b45/ffffff?text=Premium+Home+Kit'
      },
      {
        name: 'Custom Home Kit',
        description: 'A customizable kit for your club or team.',
        image: 'https://placehold.co/400x500/355b43/ffffff?text=Custom+Home+Kit'
      }
    ],

    'Away Kits': [
      {
        name: 'Classic Away Kit',
        description: 'A classic away jersey and matching shorts.',
        image: 'https://placehold.co/400x500/eeeeee/123b24?text=Classic+Away+Kit'
      },
      {
        name: 'Modern Away Kit',
        description: 'A modern design for away matches.',
        image: 'https://placehold.co/400x500/263b67/ffffff?text=Modern+Away+Kit'
      },
      {
        name: 'Premium Away Kit',
        description: 'A premium-quality away uniform.',
        image: 'https://placehold.co/400x500/9b3030/ffffff?text=Premium+Away+Kit'
      },
      {
        name: 'Custom Away Kit',
        description: 'An away kit designed to your preferences.',
        image: 'https://placehold.co/400x500/555555/ffffff?text=Custom+Away+Kit'
      }
    ],

    'Training Kits': [
      {
        name: 'Training Jersey',
        description: 'Lightweight jersey for regular training.',
        image: 'https://placehold.co/400x500/16834a/ffffff?text=Training+Jersey'
      },
      {
        name: 'Training Set',
        description: 'Matching training shirt and shorts.',
        image: 'https://placehold.co/400x500/234f75/ffffff?text=Training+Set'
      },
      {
        name: 'Team Tracksuit',
        description: 'Comfortable tracksuit for team sessions.',
        image: 'https://placehold.co/400x500/333333/ffffff?text=Team+Tracksuit'
      },
      {
        name: 'Custom Training Kit',
        description: 'Training clothing customized for your team.',
        image: 'https://placehold.co/400x500/8a6b22/ffffff?text=Custom+Training+Kit'
      }
    ],

    'Training Gear': [
      {
        name: 'Football Boots',
        description: 'Football boots for training and practice.',
        image: 'https://placehold.co/400x500/333333/ffffff?text=Football+Boots'
      },
      {
        name: 'Sports Socks',
        description: 'Comfortable socks for football players.',
        image: 'https://placehold.co/400x500/eeeeee/123b24?text=Sports+Socks'
      },
      {
        name: 'Training Bibs',
        description: 'Training bibs for team practice sessions.',
        image: 'https://placehold.co/400x500/ed9b24/123b24?text=Training+Bibs'
      },
      {
        name: 'Training Tracksuit',
        description: 'Sportswear for warm-ups and training.',
        image: 'https://placehold.co/400x500/123b24/ffffff?text=Training+Tracksuit'
      }
    ],

    'Match Equipment': [
      {
        name: 'Football',
        description: 'Match and training footballs.',
        image: 'https://placehold.co/400x500/eeeeee/123b24?text=Football'
      },
      {
        name: 'Goalkeeper Gloves',
        description: 'Gloves designed for goalkeepers.',
        image: 'https://placehold.co/400x500/16834a/ffffff?text=Goalkeeper+Gloves'
      },
      {
        name: 'Training Cones',
        description: 'Cones for drills and training exercises.',
        image: 'https://placehold.co/400x500/ed9b24/123b24?text=Training+Cones'
      },
      {
        name: 'Goal Nets',
        description: 'Football goal nets for matches and practice.',
        image: 'https://placehold.co/400x500/355b43/ffffff?text=Goal+Nets'
      }
    ]
  };

  startEnquiry(category: string): void {
    this.selectedProduct.set(category);
    this.selectedItem.set(null);
    this.currentStep.set(1);
    this.submitted.set(false);
    this.showEnquiryModal.set(true);
  }

  selectItem(item: SampleProduct): void {
    this.selectedItem.set(item);
  }

  continueToEnquiry(): void {
    if (!this.selectedItem()) {
      alert('Please select a product first.');
      return;
    }

    this.currentStep.set(2);
  }

  goBackToProducts(): void {
    this.currentStep.set(1);
  }

  closeEnquiry(): void {
    this.showEnquiryModal.set(false);
    this.selectedProduct.set('');
    this.selectedItem.set(null);
    this.currentStep.set(1);
    this.submitted.set(false);
  }

  submitEnquiry(form: NgForm): void {
    if (form.invalid || !this.selectedItem()) {
      form.control.markAllAsTouched();
      alert('Please complete all required fields correctly.');
      return;
    }

    const enquiry = {
      ...form.value,
      category: this.selectedProduct(),
      selectedItem: this.selectedItem()?.name
    };

    console.log('Product enquiry submitted:', enquiry);

    this.submitted.set(true);
  }
}
