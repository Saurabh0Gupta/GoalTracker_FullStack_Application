import { Routes } from '@angular/router';
import { onboardingGuard } from './core/gaurds/guards/onboarding.guard';
import { checkOnboardedGuard } from './core/gaurds/guards/check-onboarded.guard';
import { authGuard } from './core/gaurds/guards/auth.guard';
import { logoutGuard } from './core/gaurds/guards/logout.guard';

export const routes: Routes = [
    {path: 'login', loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)},
    {path: 'register', loadComponent: () => import('./components/register/register.component').then(m => m.RegisterComponent)},
    {path: 'onboarding/welcome', canActivate: [checkOnboardedGuard], loadComponent: () => import('./features/onboarding/welcome/welcome.component').then(m => m.WelcomeComponent)},
    {path: 'onboarding/add-first-goal', canActivate: [checkOnboardedGuard], loadComponent: () => import('./features/onboarding/add-first-goal/add-first-goal.component').then(m => m.AddFirstGoalComponent)},
    {path: 'onboarding/how-to-use', canActivate: [checkOnboardedGuard], loadComponent: () => import('./features/onboarding/how-it-works/how-it-works.component').then(m => m.HowItWorksComponent)},
    {path: 'dashboard', canActivate: [authGuard, onboardingGuard], loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)},
    {path: 'add-goal', canActivate: [authGuard], loadComponent: () => import('./features/goal/add-goal/add-goal.component').then(m => m.AddGoalComponent)},
    {path: 'rate-goal/:goalId', canActivate: [authGuard], loadComponent: () => import('./features/goal/rate-goal/rate-goal.component').then(m => m.RateGoalComponent)},
    {path: 'overall-stats', canActivate: [authGuard, onboardingGuard], loadComponent: () => import('./features/overall-stats/overall-stats.component').then(m => m.OverallStatsComponent)},
    {path: 'logout', canActivate: [logoutGuard], loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent)},
    {path: '**', redirectTo: 'login'},
];
