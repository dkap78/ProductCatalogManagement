import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../core/services/api.service';

export interface Supplier {
  supplierId: number;
  name: string;
  email: string;
}

@Injectable({
  providedIn: 'root'
})
export class SupplierService {

  private api = inject(ApiService);

  list() {
    return this.api.get<Supplier[]>('supplier');
  }

}