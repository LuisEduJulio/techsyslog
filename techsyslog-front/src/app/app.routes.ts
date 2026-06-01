import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'inicio' },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./pages/register/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/app-layout.component').then((m) => m.AppLayoutComponent),
    children: [
      {
        path: 'inicio',
        loadComponent: () =>
          import('./pages/dashboard/dashboard.component').then((m) => m.DashboardComponent),
      },
      {
        path: 'produtos',
        loadComponent: () =>
          import('./pages/products/product-list/product-list.component').then(
            (m) => m.ProductListComponent,
          ),
      },
      {
        path: 'produtos/novo',
        loadComponent: () =>
          import('./pages/products/product-form/product-form.component').then(
            (m) => m.ProductFormComponent,
          ),
      },
      {
        path: 'produtos/:id',
        loadComponent: () =>
          import('./pages/products/product-form/product-form.component').then(
            (m) => m.ProductFormComponent,
          ),
      },
      {
        path: 'pedidos',
        loadComponent: () =>
          import('./pages/orders/order-list/order-list.component').then(
            (m) => m.OrderListComponent,
          ),
      },
      {
        path: 'pedidos/novo',
        loadComponent: () =>
          import('./pages/orders/order-create/order-create.component').then(
            (m) => m.OrderCreateComponent,
          ),
      },
      {
        path: 'pedidos/:id/editar',
        loadComponent: () =>
          import('./pages/orders/order-edit/order-edit.component').then(
            (m) => m.OrderEditComponent,
          ),
      },
      {
        path: 'entregas',
        loadComponent: () =>
          import('./pages/deliveries/delivery-register/delivery-register.component').then(
            (m) => m.DeliveryRegisterComponent,
          ),
      },
      {
        path: 'notificacoes',
        loadComponent: () =>
          import('./pages/notifications/notification-list/notification-list.component').then(
            (m) => m.NotificationListComponent,
          ),
      },
    ],
  },
  { path: 'dashboard', redirectTo: 'inicio' },
  { path: '**', redirectTo: 'inicio' },
];
