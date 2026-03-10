import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home-page.component').then((m) => m.HomePageComponent)
  },
  {
    path: 'shop',
    loadComponent: () => import('./pages/shop/shop-page.component').then((m) => m.ShopPageComponent)
  },
  {
    path: 'about',
    loadComponent: () => import('./pages/about/about-page.component').then((m) => m.AboutPageComponent)
  },
  {
    path: 'accessories',
    data: { accessoriesOnly: true },
    loadComponent: () => import('./pages/shop/shop-page.component').then((m) => m.ShopPageComponent)
  },
  {
    path: 'repairs',
    loadComponent: () => import('./pages/repairs/repairs-page.component').then((m) => m.RepairsPageComponent)
  },
  {
    path: 'sell-phone',
    loadComponent: () => import('./pages/sell-phone/sell-phone-page.component').then((m) => m.SellPhonePageComponent)
  },
  {
    path: 'cart',
    loadComponent: () => import('./pages/cart/cart-page.component').then((m) => m.CartPageComponent)
  },
  {
    path: 'admin',
    loadComponent: () => import('./pages/admin-dashboard/admin-dashboard-page.component').then((m) => m.AdminDashboardPageComponent)
  },
  {
    path: 'contact',
    loadComponent: () => import('./pages/contact/contact-page.component').then((m) => m.ContactPageComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];
