import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, NgModel } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-how-it-works',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './how-it-works.component.html',
  styleUrl: './how-it-works.component.css'
})
export class HowItWorksComponent {
  selectedRating = 0;
  sampleNotes = '';

  ratingDescriptions = [
    { value: 1, label: 'Poor', description: "Didn't do it or struggled" },
    { value: 2, label: 'Below Average', description: 'Partial effort' },
    { value: 3, label: 'Average', description: 'Did it, nothing special' },
    { value: 4, label: 'Good', description: 'Solid progress' },
    { value: 5, label: 'Excellent', description: 'Exceeded expectations' }
  ];

  constructor(
    private router: Router,
    private activateRoute: ActivatedRoute
  ) {}

  goalTitle:string = '';
  ngOnInit(){
    this.activateRoute.queryParams.subscribe((params) =>{
      if(params['tile']){
        this.goalTitle = params['tile'];
      }
    })
  }

  selectRating(rating: number): void {
    this.selectedRating = rating;
  }
  goToDashboard(){
    this.router.navigate(['/dashboard']);
  }
}
