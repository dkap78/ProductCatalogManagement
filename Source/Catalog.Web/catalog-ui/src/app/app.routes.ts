import { Routes } from '@angular/router';

export const appRoutes: Routes = [

  {
    path: 'admin',
    loadChildren: () =>
      import('./admin/admin.routes')
        .then(m => m.ADMIN_ROUTES)
  },

  {
    path: 'catalog',
    loadChildren: () =>
      import('./catalog/catalog.routes')
        .then(m => m.CATALOG_ROUTES)
  },

  {
    path: '',
    redirectTo: 'admin',
    pathMatch: 'full'
  },

  {
    path: '**',
    redirectTo: 'admin'
  }

];