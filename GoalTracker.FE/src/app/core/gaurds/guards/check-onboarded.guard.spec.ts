import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { checkOnboardedGuard } from './check-onboarded.guard';

describe('checkOnboardedGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) => 
      TestBed.runInInjectionContext(() => checkOnboardedGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});
