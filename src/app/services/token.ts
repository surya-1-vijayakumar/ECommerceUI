
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  private readonly TOKEN_KEY = 'token';
  private readonly ROLE_KEY = 'role';
  private readonly USER_ID_KEY = 'userId';

  // Save JWT token
  setToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
  }

  // Get JWT token
  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  // Save user role
  setRole(role: string): void {
    localStorage.setItem(this.ROLE_KEY, role);
  }

  // Get user role
  getRole(): string | null {
    return localStorage.getItem(this.ROLE_KEY);
  }

  // Save user ID
  setUserId(userId: number): void {
    localStorage.setItem(this.USER_ID_KEY, userId.toString());
  }

  // Remove authentication details
  clearAuthData(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.ROLE_KEY);
    localStorage.removeItem(this.USER_ID_KEY);
  }

  // Check whether user is logged in
  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
