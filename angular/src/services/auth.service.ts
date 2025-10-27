import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private _token: string | null = null
  private _isAdmin: boolean = false

  constructor() {
    this._token = localStorage.getItem('authToken')
    this._isAdmin = localStorage.getItem('isAdmin') === 'true'
  }

  setAuth(token: string, isAdmin: boolean): void {
    this._token = token
    this._isAdmin = isAdmin
    localStorage.setItem('authToken', token)
    localStorage.setItem('isAdmin', isAdmin.toString())
  }

  get token(): string | null {
    return this._token
  }

  isAdmin(): boolean {
    return this._isAdmin
  }

  logout(): void {
    this._token = null
    this._isAdmin = false
    localStorage.removeItem('authToken')
    localStorage.removeItem('isAdmin')
  }

  isLoggedIn(): boolean {
    return this._token !== null
  }
}
