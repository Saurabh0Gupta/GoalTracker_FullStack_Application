import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RateGoalComponent } from './rate-goal.component';

describe('RateGoalComponent', () => {
  let component: RateGoalComponent;
  let fixture: ComponentFixture<RateGoalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RateGoalComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RateGoalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
