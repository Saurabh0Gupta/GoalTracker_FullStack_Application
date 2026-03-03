import { CanActivateFn, Router } from '@angular/router';
import { UserdataService } from '../../../service/userdata.service';
import { inject } from '@angular/core';
import { map } from 'rxjs';

export const checkOnboardedGuard: CanActivateFn = (route, state) => {
   const userService = inject(UserdataService);
    const router = inject(Router);
  
    return userService.getCurrentUser().pipe(
      map(user => {
        if (!user?.isOnboardingCompleted) {
          return true;
        }
        return router.createUrlTree(['/dashboard']);
      })
    );
};
