import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  email = '';
  password = '';

  errorMessage = '';
  isLoading = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {

    this.errorMessage = '';

    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Please enter your email and password.';
      return;
    }

    this.isLoading = true;

    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({

      next: (response) => {

        this.isLoading = false;

        const role = response.role?.toLowerCase();

        if (role === 'admin') {
          this.router.navigate(['/admin/dashboard']);
        }
        else if (role === 'customer') {
          this.router.navigate(['/home']);
        }
        else {
          this.authService.logout();
          this.errorMessage = 'Your account has an invalid role.';
        }

      },

      error: (error) => {

        this.isLoading = false;

        this.errorMessage =
          error.error?.message ||
          error.error ||
          'Invalid email or password. Please try again.';

      }

    });
  }
}