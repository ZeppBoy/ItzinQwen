import { Component, signal, effect, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './services/auth.service';
import { CommonModule, AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, CommonModule, AsyncPipe],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('Itzin');
  private authService = inject(AuthService);
  private router = inject(Router);
  currentUser = this.authService.currentUser$;
  isAuthenticated = signal(false);

  constructor() {
    // Initialize the authentication state
    effect(() => {
      const user = this.authService.getCurrentUser();
      this.isAuthenticated.set(!!user);
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }

  getCurrentYear(): number {
    return new Date().getFullYear();
  }
}
