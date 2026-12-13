import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Products } from './components/products/products';
import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { Cart } from './components/cart/cart';
import { Checkout } from './components/checkout/checkout';
import { OrderConfirmation } from './components/order-confirmation/order-confirmation';
import { OrderHistory } from './components/order-history/order-history';
import { OrderDetails } from './components/order-details/order-details';


import { AdminDashboard } from './components/admin/admin-dashboard/admin-dashboard';
import { ProductManagement } from './components/admin/product-management/product-management';
import { CategoryManagement } from './components/admin/category-management/category-management';
import { CustomerManagement } from './components/admin/customer-management/customer-management';
import { InventoryManagement } from './components/admin/inventory-management/inventory-management';

import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';
import { customerGuard } from './guards/customer-guard-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  // Public routes
  { path: 'login', component: Login },
  { path: 'register', component: Register },

  // Customer routes
  { path: 'home', component: Home, canActivate: [customerGuard] },
  { path: 'products', component: Products, canActivate: [customerGuard] },
  { path: 'cart', component: Cart, canActivate: [customerGuard] },
  {
  path: 'checkout',
  component: Checkout,
  canActivate: [customerGuard]
},
{
  path: 'order-confirmation',
  component: OrderConfirmation,
  canActivate: [customerGuard]
},
{
  path: 'orders',
  component: OrderHistory,
  canActivate: [customerGuard]
},
{
  path: 'order-details/:id',
  component: OrderDetails,
  canActivate: [customerGuard]
},

  // Admin routes
  { path: 'admin/dashboard', component: AdminDashboard, canActivate: [adminGuard] },
  { path: 'admin/products', component: ProductManagement, canActivate: [adminGuard] },
  { path: 'admin/categories', component: CategoryManagement, canActivate: [adminGuard] },
  {
  path: 'admin/inventory',
  component: InventoryManagement,
  canActivate: [adminGuard]
},
{
  path: 'admin/customers',
  component: CustomerManagement,
  canActivate: [adminGuard]
},

  // Unknown routes
  { path: '**', redirectTo: 'login' }
];