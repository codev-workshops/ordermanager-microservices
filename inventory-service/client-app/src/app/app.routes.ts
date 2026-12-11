import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: '/inventory', pathMatch: 'full' },
  {
    path: 'inventory',
    loadComponent: () =>
      import('./components/inventory-list/inventory-list.component').then(m => m.InventoryListComponent)
  },
  {
    path: 'low-stock',
    loadComponent: () =>
      import('./components/low-stock-alerts/low-stock-alerts.component').then(m => m.LowStockAlertsComponent)
  }
];
