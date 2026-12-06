import { isPlatformBrowser } from '@angular/common';
import { Component, HostListener, PLATFORM_ID, inject, signal } from '@angular/core';

export type NavSection = 'home' | 'about' | 'departments' | 'contact';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {
  private readonly platformId = inject(PLATFORM_ID);

  readonly menuOpen = signal(false);
  readonly isScrolled = signal(false);
  readonly activeSection = signal<NavSection>('home');

  @HostListener('window:scroll')
  onWindowScroll(): void {
    if (!isPlatformBrowser(this.platformId)) {
      return;
    }
    this.isScrolled.set(window.scrollY > 18);
  }

  toggleMenu(): void {
    this.menuOpen.update((open) => !open);
  }

  selectSection(section: NavSection): void {
    this.activeSection.set(section);
    this.menuOpen.set(false);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }
}
