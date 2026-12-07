import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Products } from './components/products/products';
import { Login } from './components/login/login';
import { Cart } from './components/cart/cart';

import { ProductManagement } from './components/admin/product-management/product-management';
import { CategoryManagement } from './components/admin/category-management/category-management';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'products', component: Products },
  { path: 'login', component: Login },
  { path: 'cart', component: Cart },
  { path: 'admin/products', component: ProductManagement },
  { path: 'admin/categories', component: CategoryManagement }
];