import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { TokenService } from '../../services/token';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {

  constructor(
    public tokenService: TokenService,
    private router: Router
  ) {}

  logout(): void {
    this.tokenService.clearAuthData();
    this.router.navigate(['/login']);
  }
}