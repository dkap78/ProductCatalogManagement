import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../core/services/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {

  private api = inject(ApiService);

  history(catalogId: number) {
    return this.api.get(`payment/${catalogId}`);
  }

}