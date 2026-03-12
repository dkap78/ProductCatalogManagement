import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../core/services/api.service';

export interface Catalog {
  catalogId: number;
  catalogCode: string;
  customerName: string;
}

@Injectable({
  providedIn: 'root'
})
export class CatalogService {

  private api = inject(ApiService);

  list() {
    return this.api.get<Catalog[]>('catalog');
  }

}