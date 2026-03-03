import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddFirstGoalComponent } from './add-first-goal.component';

describe('AddFirstGoalComponent', () => {
  let component: AddFirstGoalComponent;
  let fixture: ComponentFixture<AddFirstGoalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddFirstGoalComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddFirstGoalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
