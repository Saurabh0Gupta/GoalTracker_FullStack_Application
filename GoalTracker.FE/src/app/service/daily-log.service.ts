import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DailyLogService {

  constructor(private http : HttpClient) { }

  apiUr = environment.apiUrl + 'DailyGoalLog';

  createDailyLog(logData: any) : Observable<any> {
    return this.http.post(this.apiUr, logData, { withCredentials: true });
  }
}
