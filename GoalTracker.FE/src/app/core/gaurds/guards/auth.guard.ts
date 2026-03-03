import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const authGuard: CanActivateFn = () => {
  const router = inject(Router);
  const userId = localStorage.getItem('userId');

  if (!userId) {
    return router.createUrlTree(['/login']);
  }
  return true;
};
