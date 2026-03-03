import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GoalService } from '../../../service/goal.service';
import { DailyLogService } from '../../../service/daily-log.service';
import { ToastService } from '../../../service/toast.service';

@Component({
  selector: 'app-rate-goal',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './rate-goal.component.html',
  styleUrl: './rate-goal.component.css'
})
export class RateGoalComponent {
  ratingLabels = ['', 'Poor', 'Below Average', 'Average', 'Good', 'Excellent'];
  goal: any;
  selectedRating = 0;
  notes = '';
  maxNotesLength = 200;
  goalId: any;
  submitting = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private goalService: GoalService,
    private dailyLogService: DailyLogService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.goalId = params.get('goalId');
    });
    
    if (!this.goalId) {
      this.router.navigate(['/dashboard']);
    }
    this.getGoalById(this.goalId);
  }

  getGoalById(goalId:any){
    this.goalService.getGoalById(goalId).subscribe({
      next: (res) => this.goal = res,
      error: (err) => {
        console.error('Error fetching goal:', err);
        this.router.navigate(['/dashboard']);
      }
    })
  }
  cancel(): void {
    this.router.navigate(['/dashboard']);
  }

  getStarsArray(): number[] {
    return [1, 2, 3, 4, 5];
  }

  saveRating(): void {
    if (this.selectedRating === 0) return;
    this.submitting = true;

    const data = {
      notes: this.notes,
      goalId: this.goalId,
      rating: this.selectedRating
    };

    this.dailyLogService.createDailyLog(data).subscribe({
      next: () => {
        this.toastService.success('Rating saved! Keep up the streak 🔥');
        this.router.navigate(['/dashboard']);
      },
      error: () => {
        this.toastService.error('Failed to save rating. Please try again.');
        this.submitting = false;
      }
    });
  }

  selectRating(rating: number): void {
    this.selectedRating = rating;
  }
}
