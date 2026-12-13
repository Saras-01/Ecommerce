import { Routes } from '@angular/router';

import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';
import { customerGuard } from './guards/customer-guard-guard';

export const routes: Routes = [

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  // Public routes
  {
    path: 'login',
    loadComponent: () =>
      import('./components/login/login').then(m => m.Login)
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./components/register/register').then(m => m.Register)
  },

  // Customer routes
  {
    path: 'home',
    loadComponent: () =>
      import('./components/home/home').then(m => m.Home),
    canActivate: [customerGuard]
  },
  {
    path: 'products',
    loadComponent: () =>
      import('./components/products/products').then(m => m.Products),
    canActivate: [customerGuard]
  },
  {
    path: 'cart',
    loadComponent: () =>
      import('./components/cart/cart').then(m => m.Cart),
    canActivate: [customerGuard]
  },
  {
    path: 'checkout',
    loadComponent: () =>
      import('./components/checkout/checkout').then(m => m.Checkout),
    canActivate: [customerGuard]
  },
  {
    path: 'order-confirmation',
    loadComponent: () =>
      import('./components/order-confirmation/order-confirmation')
        .then(m => m.OrderConfirmation),
    canActivate: [customerGuard]
  },
  {
    path: 'orders',
    loadComponent: () =>
      import('./components/order-history/order-history')
        .then(m => m.OrderHistory),
    canActivate: [customerGuard]
  },
  {
    path: 'order-details/:id',
    loadComponent: () =>
      import('./components/order-details/order-details')
        .then(m => m.OrderDetails),
    canActivate: [customerGuard]
  },

  // Admin routes
  {
    path: 'admin/dashboard',
    loadComponent: () =>
      import('./components/admin/admin-dashboard/admin-dashboard')
        .then(m => m.AdminDashboard),
    canActivate: [adminGuard]
  },
  {
    path: 'admin/products',
    loadComponent: () =>
      import('./components/admin/product-management/product-management')
        .then(m => m.ProductManagement),
    canActivate: [adminGuard]
  },
  {
    path: 'admin/categories',
    loadComponent: () =>
      import('./components/admin/category-management/category-management')
        .then(m => m.CategoryManagement),
    canActivate: [adminGuard]
  },
  {
    path: 'admin/inventory',
    loadComponent: () =>
      import('./components/admin/inventory-management/inventory-management')
        .then(m => m.InventoryManagement),
    canActivate: [adminGuard]
  },
  {
    path: 'admin/customers',
    loadComponent: () =>
      import('./components/admin/customer-management/customer-management')
        .then(m => m.CustomerManagement),
    canActivate: [adminGuard]
  },

  // Unknown routes
  { path: '**', redirectTo: 'login' }

];