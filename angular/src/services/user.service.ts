import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, map } from 'rxjs';
import { User } from '../classes/User';
import { AuthService } from './auth.service';
import { LoginResponse } from '../classes/LoginResponse';

interface AuthResponse {
  token: string;
}

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private apiUrl = 'https://localhost:7177';

  constructor(private http: HttpClient,private authService: AuthService) {}

  register(user: Omit<User, 'id' | 'isAdmin'>): Observable<string> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, user).pipe(
      tap(response => localStorage.setItem('authToken', response.token)),
      map(response => response.token)
    );
  }

  
  login(email: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/login`, { email, password })
      .pipe(
        tap(({ token, isAdmin }) => {
          this.authService.setAuth(token, isAdmin);
        })
      );
  }

  getAll(): Observable<User[]> {
    return this.http.get<User[]>(this.apiUrl);
  }

  getById(id: number): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/${id}`);
  }
}
