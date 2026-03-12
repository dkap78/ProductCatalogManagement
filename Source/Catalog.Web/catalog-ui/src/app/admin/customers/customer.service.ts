import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../core/services/api.service';

export interface Customer {
  customerId: number;
  name: string;
  email: string;
  phone: string;
}

@Injectable({
  providedIn: 'root'
})
export class CustomerService {

  private api = inject(ApiService);

  list() {
    return this.api.get<Customer[]>('customer');
  }

  create(customer: Customer) {
    return this.api.post('customer', customer);
  }

}