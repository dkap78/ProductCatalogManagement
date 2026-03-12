import { Routes } from '@angular/router';

import { AdminLayoutComponent }
  from './layout/admin-layout.component';

import { LoginComponent }
  from './auth/login.component';

import { AuthGuard }
  from '../core/guards/auth.guard';

export const ADMIN_ROUTES: Routes = [

  {
    path: 'login',
    component: LoginComponent
  },

  {
    path: '',
    component: AdminLayoutComponent,
    canActivate: [AuthGuard],
    children: [

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./dashboard/dashboard.component')
            .then(c => c.DashboardComponent)
      },

      {
        path: 'customers',
        loadComponent: () =>
          import('./customers/customer-list.component')
            .then(c => c.CustomerListComponent)
      },

      {
        path: 'suppliers',
        loadComponent: () =>
          import('./suppliers/supplier-list.component')
            .then(c => c.SupplierListComponent)
      },

      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      }

    ]
  }

];