import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private apiUrl = environment.apiUrl + 'User';

  constructor(private http: HttpClient) { }

  getUser(userId: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/${userId}`, { withCredentials: true });
  }

  completeOnboarding(userId: string): Observable<any> {
    return this.http.patch(`${this.apiUrl}/${userId}/complete-onboarding`, {}, { withCredentials: true });
  }
}
