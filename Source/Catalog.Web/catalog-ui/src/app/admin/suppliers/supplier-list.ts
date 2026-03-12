import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal
} from '@angular/core';

import { MatTableModule } from '@angular/material/table';
import { SupplierService, Supplier } from './supplier.service';

@Component({
  selector: 'supplier-list',
  imports: [MatTableModule],
  templateUrl: './supplier-list.html',
  styleUrl: './supplier-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SupplierListComponent {

  private service = inject(SupplierService);

  readonly suppliers = signal<Supplier[]>([]);

  load() {
    this.service.list()
      .subscribe(data => this.suppliers.set(data));
  }

}