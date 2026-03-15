import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { GoalService } from '../../service/goal.service';
import { ToastService } from '../../service/toast.service';
import { AuthService } from '../../service/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {
  goals: any[] = [];
  loading = true;

  // Edit goal state
  editForm!: FormGroup;
  editingGoal: any = null;
  editSubmitting = false;

  // Delete state
  goalToDelete: any = null;
  deleteSubmitting = false;

  userName = localStorage.getItem('userName')?.split(' ')[0] || 'there';

  constructor(
    private router: Router,
    private goalService: GoalService,
    private toastService: ToastService,
    private authService: AuthService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.getAllGoals();
  }

  getAllGoals(): void {
    this.loading = true;
    this.goalService.getAllGoals().subscribe({
      next: (res) => {
        this.goals = res;
        this.loading = false;
      },
      error: () => {
        this.toastService.error('Failed to load goals. Please try again.');
        this.loading = false;
      }
    });
  }

  get ratedTodayCount(): number {
    return this.goals.filter(g => g.isCompletedToday).length;
  }

  addGoal(): void {
    this.router.navigate(['/add-goal']);
  }

  openOverallStats(): void {
    this.router.navigate(['/overall-stats']);
  }

  rateGoal(goalId: string): void {
    this.router.navigate(['/rate-goal', goalId]);
  }

  // ── Edit ──────────────────────────────────────────────
  openEdit(goal: any): void {
    this.editingGoal = goal;
    this.editForm = this.fb.group({
      title: [goal.title, [Validators.required, Validators.maxLength(200)]],
      description: [goal.description || '', Validators.maxLength(500)]
    });
  }

  closeEdit(): void {
    this.editingGoal = null;
  }

  submitEdit(): void {
    if (this.editForm.invalid) return;
    this.editSubmitting = true;

    this.goalService.updateGoal(this.editingGoal.id, this.editForm.value).subscribe({
      next: () => {
        this.toastService.success('Goal updated successfully!');
        this.editSubmitting = false;
        this.closeEdit();
        this.getAllGoals();
      },
      error: () => {
        this.toastService.error('Failed to update goal. Please try again.');
        this.editSubmitting = false;
      }
    });
  }

  // ── Delete ────────────────────────────────────────────
  confirmDelete(goal: any): void {
    this.goalToDelete = goal;
  }

  cancelDelete(): void {
    this.goalToDelete = null;
  }

  submitDelete(): void {
    if (!this.goalToDelete) return;
    this.deleteSubmitting = true;

    this.goalService.deleteGoal(this.goalToDelete.id).subscribe({
      next: () => {
        this.toastService.success('Goal deleted.');
        this.deleteSubmitting = false;
        this.goalToDelete = null;
        this.getAllGoals();
      },
      error: () => {
        this.toastService.error('Failed to delete goal. Please try again.');
        this.deleteSubmitting = false;
      }
    });
  }

  // ── Stats ─────────────────────────────────────────────
  goalStats: any = null;
  statsLoading = false;

  openStats(goal: any): void {
    this.goalStats = { title: goal.title };
    this.statsLoading = true;
    this.goalService.getGoalStats(goal.id).subscribe({
      next: (stats) => {
        this.goalStats = stats;
        this.statsLoading = false;
      },
      error: () => {
        this.toastService.error('Failed to load statistics.');
        this.goalStats = null;
        this.statsLoading = false;
      }
    });
  }

  closeStats(): void {
    this.goalStats = null;
  }

  getRatingColor(rating: number | null): string {
    if (!rating) return 'bg-gray-200';
    if (rating >= 5) return 'bg-green-500';
    if (rating >= 4) return 'bg-indigo-500';
    if (rating >= 3) return 'bg-yellow-400';
    if (rating >= 2) return 'bg-orange-400';
    return 'bg-red-400';
  }

  getRatingBarWidth(rating: number | null): string {
    return rating ? `${(rating / 5) * 100}%` : '0%';
  }

  // ── Logout ────────────────────────────────────────────
  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  getStreakEmoji(streak: number): string {
    if (streak === 0) return '';
    if (streak < 7) return '🔥';
    if (streak < 30) return '🔥🔥';
    return '🔥🔥🔥';
  }
}
