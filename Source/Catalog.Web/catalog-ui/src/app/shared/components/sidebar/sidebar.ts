import {
  ChangeDetectionStrategy,
  Component
} from '@angular/core';

import { RouterLink } from '@angular/router';

import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  imports: [
    RouterLink,
    MatListModule,
    MatIconModule
  ],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'sidebar'
  }
})
export class SidebarComponent {

  readonly menu: MenuItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/admin/dashboard' },
    { label: 'Customers', icon: 'people', route: '/admin/customers' },
    { label: 'Suppliers', icon: 'business', route: '/admin/suppliers' },
    { label: 'Catalogs', icon: 'view_module', route: '/admin/catalogs' },
    { label: 'Orders', icon: 'shopping_cart', route: '/admin/orders' },
    { label: 'Payments', icon: 'payments', route: '/admin/payments' },
    { label: 'Logs', icon: 'description', route: '/admin/logs' }
  ];

}