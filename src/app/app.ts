import { Component, OnDestroy } from '@angular/core';
import {
  RouterOutlet,
  RouterLink,
  RouterLinkActive,
  Router,
  NavigationEnd
} from '@angular/router';

import { filter, Subscription } from 'rxjs';
import { AuthService } from './services/auth';
import { TokenService } from './services/token';

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnDestroy {

  showNavigation = false;
  isAdmin = false;
  isCustomer = false;

  private routerSubscription: Subscription;

  constructor(
    private router: Router,
    private authService: AuthService,
    private tokenService: TokenService
  ) {

    this.updateNavigation(this.router.url);

    this.routerSubscription = this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd)
      )
      .subscribe(event => {
        const navigation = event as NavigationEnd;
        this.updateNavigation(navigation.urlAfterRedirects);
      });
  }

  private updateNavigation(url: string): void {

    const currentPath = url.split('?')[0].split('#')[0];

    const isLoginOrRegister =
      currentPath === '/login' ||
      currentPath === '/register';

    const hasToken = this.tokenService.hasToken();
    const role = this.tokenService.getUserRole()?.toLowerCase();

    this.showNavigation = hasToken && !isLoginOrRegister;

    this.isAdmin = this.showNavigation && role === 'admin';
    this.isCustomer = this.showNavigation && role === 'customer';
  }

  logout(): void {

    this.authService.logout();

    this.showNavigation = false;
    this.isAdmin = false;
    this.isCustomer = false;

    this.router.navigate(['/login']);
  }

  ngOnDestroy(): void {
    this.routerSubscription.unsubscribe();
  }
}