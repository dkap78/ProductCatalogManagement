import { Injectable, inject } from '@angular/core';
import { ApiService } from '../../core/services/api.service';

@Injectable({
  providedIn: 'root'
})
export class LogService {

  private api = inject(ApiService);

  list() {
    return this.api.get('systemlog');
  }

}