import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {environment} from '../environment'; 

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(private http: HttpClient,
  ) { }

  apiUrl = environment.apiUrl;
  register(userData:any):Observable<any> {
    return this.http.post(this.apiUrl + 'Auth/register', userData, { withCredentials: true });
  }

  login(userData:any):Observable<any> {
    return this.http.post(this.apiUrl + 'Auth/login', userData, { withCredentials: true });
  }

  logout(): void {
    localStorage.removeItem('userId');
    localStorage.removeItem('userName');
  }
}
