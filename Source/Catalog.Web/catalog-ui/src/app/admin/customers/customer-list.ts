import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';

import { MatTableModule } from '@angular/material/table';
import { ApiService } from '../../core/services/api.service';
import { CustomerService } from './customer.service';

interface Customer {
  customerId: number;
  name: string;
  email: string;
  phone: string;
}

@Component({
  selector: 'customer-list',
  imports: [MatTableModule],
  templateUrl: './customer-list.html',
  styleUrl: './customer-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CustomerListComponent {

  private service = inject(CustomerService);

  readonly customers = signal<Customer[]>([]);

  readonly total = computed(() => this.customers().length);

  load() {
    this.service.list()
      .subscribe(data => this.customers.set(data));
  }

}