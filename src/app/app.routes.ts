
import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { SportswearEquipment } from './pages/departments/sportswear-equipment/sportswear-equipment';

export const routes: Routes = [
  {
    path: '',
    component: Home
  },
  {
    path: 'departments/sportswear-equipment',
    component: SportswearEquipment
  },
  {
    path: '**',
    redirectTo: ''
  }
];
