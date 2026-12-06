import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'livros/genesis' },
  {
    path: 'livros/:livro',
    loadComponent: () => import('./timeline/timeline').then((m) => m.Timeline),
  },
  { path: '**', redirectTo: 'livros/genesis' },
];
