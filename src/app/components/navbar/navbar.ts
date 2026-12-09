import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TokenService } from '../../services/token';
import { CartService } from '../../services/cart';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {

  constructor(
    private tokenService: TokenService,
    private cartService: CartService
  ) {}

  get isLoggedIn(): boolean {
    return this.tokenService.hasToken();
  }

  get userRole(): string | null {
    return this.tokenService.getUserRole()?.toLowerCase() ?? null;
  }

  get cartCount(): number {
    return this.cartService.getCartCount();
  }
}