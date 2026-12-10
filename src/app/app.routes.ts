
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { AcademyScouting } from './pages/departments/academy-scouting/academy-scouting';
import { SportswearEquipment } from './pages/departments/sportswear-equipment/sportswear-equipment';
import { FriendlyGamesEventsCompetitions } from './pages/departments/friendly-games-events-competitions/friendly-games-events-competitions';
import { InternationalRelations } from './pages/departments/international-relations/international-relations';
import { CommercialSponsorship } from './pages/departments/commercial-sponsorship/commercial-sponsorship';
import { ClubServices } from './pages/departments/club-services/club-services';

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
    path: 'departments/friendly-games-events-competitions',
    component: FriendlyGamesEventsCompetitions
  },
  {
    path: 'departments/international-relations',
    component: InternationalRelations
  },
  {
    path: 'departments/commercial-sponsorship',
    component: CommercialSponsorship
  },
  {
    path: 'departments/club-services',
    component: ClubServices
  },
  {
    path: 'departments/academy-scouting',
    component: AcademyScouting
  },
  {
    path: '**',
    redirectTo: ''
  }
];
