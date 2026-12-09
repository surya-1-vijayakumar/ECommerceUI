
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import {
  AuthService,
  AuthResponse
} from '../../services/auth.service';

import { TokenService } from '../../services/token';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  loginForm;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private tokenService: TokenService,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onLogin(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.authService.login({
      email: this.loginForm.value.email!,
      password: this.loginForm.value.password!
    }).subscribe({

      next: (response: AuthResponse) => {
        this.tokenService.setToken(response.token);
        this.tokenService.setRole(response.role);
        this.tokenService.setUserId(response.userId);

        this.successMessage = 'Login successful!';
        this.isLoading = false;

        this.router.navigate(['/']);
      },

      error: (error: HttpErrorResponse) => {
        this.errorMessage =
          error.error?.message || 'Login failed. Please try again.';

        this.isLoading = false;
      }
    });
  }
}
