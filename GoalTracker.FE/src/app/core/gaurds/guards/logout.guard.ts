import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const logoutGuard: CanActivateFn = () => {
  const router = inject(Router);
  localStorage.removeItem('userId');
  localStorage.removeItem('userName');
  return router.createUrlTree(['/login']);
};
