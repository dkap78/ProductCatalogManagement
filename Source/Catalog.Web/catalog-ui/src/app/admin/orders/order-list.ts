import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal
} from '@angular/core';

import { OrderService } from './order.service';

@Component({
  selector: 'order-list',
  templateUrl: './order-list.html',
  styleUrl: './order-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class OrderListComponent {

  private service = inject(OrderService);

  readonly orders = signal<any[]>([]);

}