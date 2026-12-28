import { Routes } from '@angular/router';
import { HomePage } from './features/home/home-page';

export const routes: Routes = [
  { path: '', component: HomePage },
  {
    path: 'tarot',
    loadComponent: () => import('./features/tarot/tarot-page').then((m) => m.TarotPage),
  },
  { path: '**', redirectTo: '' },
];
