import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class GoalService {

  url = environment.apiUrl + 'Goals';
  userId = localStorage.getItem('userId');

  constructor(private httpclient: HttpClient) {
  }

  createGoal(goalData: any) : Observable<any> {
    return this.httpclient.post(this.url, goalData, { withCredentials: true });
  }

  getAllGoals(): Observable<any> {
    return this.httpclient.get(this.url + `/goalByUserId/${this.userId}`, { withCredentials: true });
  }

  getGoalById(goalId: string): Observable<any> {
    return this.httpclient.get(this.url + `/${goalId}`, { withCredentials: true });
  }

  updateGoal(goalId: string, goalData: any): Observable<any> {
    return this.httpclient.put(this.url + `/${goalId}`, goalData, { withCredentials: true });
  }

  deleteGoal(goalId: string): Observable<any> {
    return this.httpclient.delete(this.url + `/${goalId}`, { withCredentials: true });
  }

  deleteGoalById(goalId: string): Observable<any> {
    console.log('Deleting goal with ID:', goalId);
    return this.httpclient.delete(this.url + `/${goalId}`, { withCredentials: true });
  }

  getGoalStats(goalId: string): Observable<any> {
    return this.httpclient.get(this.url + `/${goalId}/stats`, { withCredentials: true });
  }
}
