import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from '../../../service/user.service';

@Component({
  selector: 'app-welcome',
  standalone: true,
  imports: [],
  templateUrl: './welcome.component.html',
  styleUrl: './welcome.component.css'
})
export class WelcomeComponent {

  userName: string = localStorage.getItem('userName') || 'User';

  constructor(private router: Router, private userService: UserService) {}

  getStarted(): void {
    const userId = localStorage.getItem('userId');
    if (!userId) {
      this.router.navigate(['/login']);
      return;
    }

    this.userService.completeOnboarding(userId).subscribe({
      next: () => this.router.navigate(['/onboarding/add-first-goal']),
      error: () => this.router.navigate(['/onboarding/add-first-goal'])
    });
  }
}
