import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../services/token';

export const adminGuard: CanActivateFn = () => {

  const tokenService = inject(TokenService);
  const router = inject(Router);

  if (!tokenService.hasToken()) {
    return router.createUrlTree(['/login']);
  }

  const role = tokenService.getUserRole()?.toLowerCase();

if (role === 'admin') {
  return true;
}

  return router.createUrlTree(['/home']);
};