
import { Component } from '@angular/core';
import { Home } from './pages/home/home';
import { Navbar } from './components/navbar/navbar';
import { Footer } from './components/footer/footer';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Home, Navbar, Footer],
  template: `
    <app-navbar></app-navbar>
    <app-home></app-home>
    <app-footer></app-footer>
  `,
  styleUrl: './app.css'
})
export class App {}
