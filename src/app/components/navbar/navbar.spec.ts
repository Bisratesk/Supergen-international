import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Navbar } from './navbar';

describe('Navbar', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Navbar],
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);
    component = fixture.componentInstance;
    fixture.detectChanges();
    await fixture.whenStable();
  });

  it('should create with corporate crest and CTA button', () => {
    expect(component).toBeTruthy();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.brand-crest svg')).toBeTruthy();
    expect(compiled.querySelector('.nav-cta')?.textContent).toContain('Partner With Us');
  });

  it('should toggle mobile menu and update active section', () => {
    component.toggleMenu();
    expect(component.menuOpen()).toBe(true);

    component.selectSection('departments');
    expect(component.activeSection()).toBe('departments');
    expect(component.menuOpen()).toBe(false);
  });
});
