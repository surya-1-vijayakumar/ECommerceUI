
import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Categories } from './pages/categories/categories';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { Cart } from './pages/cart/cart';
import { Checkout } from './pages/checkout/checkout';
import { OrderConfirmation } from './pages/order-confirmation/order-confirmation';
import { OrderHistory } from './pages/order-history/order-history';
import { OrderDetails } from './pages/order-details/order-details';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    canActivate: [authGuard]
  },
  {
    path: 'categories',
    component: Categories,
    canActivate: [authGuard]
  },
  {
    path: 'cart',
    component: Cart,
    canActivate: [authGuard]
  },
  {
    path: 'checkout',
    component: Checkout,
    canActivate: [authGuard]
  },
  {
    path: 'orders',
    component: OrderHistory,
    canActivate: [authGuard]
  },
  {
    path: 'order-details/:id',
    component: OrderDetails,
    canActivate: [authGuard]
  },
  {
    path: 'order-confirmation/:id',
    component: OrderConfirmation,
    canActivate: [authGuard]
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'register',
    component: Register
  },
  {
    path: 'admin',
    component: Home,
    canActivate: [roleGuard]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
