import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { catchError, map, of } from 'rxjs';
import { AuthApi, CurrentUser } from './auth-api';

// Protects /admin/* routes so only logged-in admins can open them.
export const adminGuard: CanActivateFn = () => {
  const authApi = inject(AuthApi);
  const http = inject(HttpClient);
  const router = inject(Router);

  const cached = authApi.currentUser();
  if (cached !== null) {
    return cached.isAdmin ? true : router.createUrlTree(['/']);
  }

  // On a fresh page reload, currentUser() may not have finished loading yet.
  return http.get<CurrentUser>('/api/auth/me').pipe(
    map((user) => {
      authApi.currentUser.set(user);
      return user.isAdmin ? true : router.createUrlTree(['/']);
    }),
    catchError(() => {
      authApi.currentUser.set(null);
      return of(router.createUrlTree(['/login']));
    }),
  );
};
