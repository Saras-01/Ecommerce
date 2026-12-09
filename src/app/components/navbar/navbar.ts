import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TokenService } from '../../services/token';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {

  constructor(private tokenService: TokenService) {}

  get isLoggedIn(): boolean {
    return this.tokenService.hasToken();
  }

  get userRole(): string | null {
    return this.tokenService.getUserRole()?.toLowerCase() ?? null;
  }

}