import { Routes } from '@angular/router';
import {
  canActivate,
  redirectLoggedInTo,
  redirectUnauthorizedTo,
} from '@angular/fire/auth-guard';

const redirectToUnauthorizedToLogin = () => redirectUnauthorizedTo(['auth']);
const redirectAuthorizedToHome = () => redirectLoggedInTo(['home']);

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./tab1/authentication/authentication.routes').then(
        (m) => m.routes
      ),
    ...canActivate(redirectAuthorizedToHome),
  },
  {
    path: 'home',
    loadComponent: () =>
      import('./tab1/home/home.component').then((m) => m.HomeComponent),
    ...canActivate(redirectToUnauthorizedToLogin),
  },
  {
    path: '**',
    redirectTo: 'home',
    pathMatch: 'full',
  },
];
