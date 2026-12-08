import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Products } from './components/products/products';
import { Login } from './components/login/login';
import { Cart } from './components/cart/cart';

import { ProductManagement } from './components/admin/product-management/product-management';
import { CategoryManagement } from './components/admin/category-management/category-management';

import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },

  { path: 'home', component: Home },

  { path: 'products', component: Products },

  { path: 'login', component: Login },

  {
    path: 'cart',
    component: Cart,
    canActivate: [authGuard]
  },

  {
    path: 'admin/products',
    component: ProductManagement,
    canActivate: [adminGuard]
  },

  {
    path: 'admin/categories',
    component: CategoryManagement,
    canActivate: [adminGuard]
  },

  { path: '**', redirectTo: 'home' }
];