import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MockDataService } from '../../../service/mock-data.service';
import { GoalService } from '../../../service/goal.service';

@Component({
  selector: 'app-add-first-goal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-first-goal.component.html',
  styleUrl: './add-first-goal.component.css'
})
export class AddFirstGoalComponent {

  goalForm: FormGroup;
  templates: any[] = [];
  
  constructor(
    private fb: FormBuilder,
    private router: Router,
    private mockData: MockDataService,
    private goalService: GoalService
  ) {
    this.goalForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', [Validators.maxLength(500)]]
    });

    this.templates = this.mockData.getGoalTemplates();
  }

  skip(){
    this.router.navigate(['/dashboard']);
  }

  onSubmit(){
    if(this.goalForm.invalid){
      Object.keys(this.goalForm.controls).forEach(key => {
        this.goalForm.get(key)?.markAsTouched();
      });
      return;
    }

    this.goalService.createGoal(this.goalForm.value).subscribe({
      next:() =>{
        this.router.navigate(['/onboarding/how-to-use'], {queryParams: { tile: this.goalForm.value.title }});
      },
      error: (err) => {
        console.error('Error creating goal:', err);
      }
    })
  }

  addExistingGoal(template:any){
    this.goalForm.patchValue({
      title: template.title,
      description: template.description
    });
  }

  get title(){
    return this.goalForm.get('title');
  }
  get description(){
    return this.goalForm.get('description');
  }
}
