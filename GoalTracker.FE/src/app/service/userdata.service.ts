import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})
export class UserdataService {

   constructor(private http: HttpClient,
   ) { }
 
   apiUrl = environment.apiUrl + 'User';

  getCurrentUser():Observable<any>{
    var userId = localStorage.getItem('userId');
    return this.http.get(this.apiUrl + `/${userId}`, { withCredentials: true }).pipe(
    )
  }

}
