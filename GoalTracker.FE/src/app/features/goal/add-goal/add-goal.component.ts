import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MockDataService } from '../../../service/mock-data.service';
import { Router } from '@angular/router';
import { GoalService } from '../../../service/goal.service';
import { ToastService } from '../../../service/toast.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-add-goal',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './add-goal.component.html',
  styleUrl: './add-goal.component.css'
})
export class AddGoalComponent implements OnInit {
  goalForm: FormGroup;
  templates: any[] = [];
  activeGoalsCount = 0;
  maxGoals = 7;
  submitting = false;

  constructor(
    private fb: FormBuilder,
    private mockData: MockDataService,
    private goalService: GoalService,
    private toastService: ToastService,
    private router: Router
  ) {
    this.goalForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(500)]]
    });

    this.templates = this.mockData.getGoalTemplates();
  }

  ngOnInit(): void {
    this.goalService.getAllGoals().subscribe({
      next: (goals: any[]) => this.activeGoalsCount = goals.length,
      error: () => this.activeGoalsCount = 0
    });
  }

  useTemplate(template: any): void {
    this.goalForm.patchValue({
      title: template.title,
      description: template.description
    });
  }

  onSubmit(): void {
    if (this.goalForm.invalid) {
      Object.keys(this.goalForm.controls).forEach(key => {
        this.goalForm.get(key)?.markAsTouched();
      });
      return;
    }

    if (this.activeGoalsCount >= this.maxGoals) {
      alert(`Maximum ${this.maxGoals} active goals allowed`);
      return;
    }

    this.submitting = true;
    this.goalService.createGoal(this.goalForm.value).subscribe({
      next: () => {
        this.toastService.success('Goal created successfully!');
        this.router.navigate(['/dashboard']);
      },
      error: () => {
        this.toastService.error('Failed to create goal. Please try again.');
        this.submitting = false;
      }
    })
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  get title() { return this.goalForm.get('title'); }
  get description() { return this.goalForm.get('description'); }
}
