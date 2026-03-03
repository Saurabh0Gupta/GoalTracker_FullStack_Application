import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { UserdataService } from '../../../service/userdata.service';

export const onboardingGuard: CanActivateFn = () => {
  const userService = inject(UserdataService);
  const router = inject(Router);

  return userService.getCurrentUser().pipe(
    map(user => {
      if (!user?.isOnboardingCompleted) {
        return router.createUrlTree(['/onboarding/welcome']);
      }
      return true;
    })
  );
};

