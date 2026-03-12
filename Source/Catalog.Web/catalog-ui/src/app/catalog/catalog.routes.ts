import { Routes } from '@angular/router';

export const CATALOG_ROUTES: Routes = [

  {
    path: ':token',
    loadComponent: () =>
      import('./viewer/catalog-viewer.component')
        .then(c => c.CatalogViewerComponent)
  },

  {
    path: '',
    redirectTo: '/',
    pathMatch: 'full'
  }

];